using AnalisisVentas.Data.Common;
using AnalisisVentas.Data.DTOs;
using AnalisisVentas.Data.Entities.Db;
using AnalisisVentas.Data.Entities.Dwh.Facts;
using AnalisisVentas.Data.Interfaces;

namespace AnalisisVentas.Worker.Loaders
{
    // Responsable de transformar los datos extraídos de múltiples fuentes
    // y cargarlos en la tabla de hechos Fact_Ventas del DWH

    public class FactLoader
    {
        private readonly IDwhRepository _dwhRepository;
        private readonly ILogger<FactLoader> _logger;

        public FactLoader(IDwhRepository dwhRepository, ILogger<FactLoader> logger)
        {
            _dwhRepository = dwhRepository;
            _logger = logger;
        }

        public async Task LoadFactsAsync(
            CsvExtractionResult csvData,
            ApiExtractionResult apiData,
            DbExtractionResult dbData)
        {
            _logger.LogInformation("--- Iniciando Carga de Hechos (Fact_Ventas) al Data Warehouse ---");

            var factsVentas = new List<FactVentas>();

            // 1. Transformar Ventas de CSV 
            SafeTransform("CSV", () => TransformCsvFacts(csvData), factsVentas);

            // 2. Transformar Ventas Históricas de BD Relacional 
            SafeTransform("BD Relacional", () => TransformDbFacts(dbData.Sales), factsVentas);

            // 3. Persistir todos los hechos en el DWH
            _logger.LogInformation("Total de hechos a insertar: {Total}", factsVentas.Count);

            try
            {
                await _dwhRepository.SaveFactVentasAsync(factsVentas);

                _logger.LogInformation("==========================================================================");
                _logger.LogInformation(" CARGA DE FACT_VENTAS COMPLETADA CON ÉXITO ({Total} registros)", factsVentas.Count);
                _logger.LogInformation("==========================================================================");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico al persistir Fact_Ventas en el DWH. Se requiere revisión manual.");
                throw;
            }
        }

        private IEnumerable<FactVentas> TransformCsvFacts(CsvExtractionResult csvData)
        {
            var csvOrders = csvData.Orders.ToDictionary(o => o.OrderID);

            foreach (var detail in csvData.Details)
            {
                if (!csvOrders.TryGetValue(detail.OrderID, out var order))
                {
                    _logger.LogWarning("Detalle huérfano ignorado: OrderID={Id}", detail.OrderID);
                    continue;
                }

                yield return new FactVentas
                {
                    IdVenta_Origen = order.OrderID,
                    IdTiempo       = order.OrderDate.Date.ToIdTiempo(),
                    IdCliente      = order.CustomerID,
                    IdProducto     = detail.ProductID,
                    IdFuente       = (int)FuenteDatosEnum.Csv,
                    Cantidad       = detail.Quantity,
                    PrecioUnitario = DwhExtensions.CalculateUnitPrice(detail.Quantity, detail.TotalPrice),
                    TotalVenta     = detail.TotalPrice
                };
            }
        }

        private static IEnumerable<FactVentas> TransformDbFacts(IEnumerable<HistoricalSale> sales)
        {
            return sales.Select(sale => new FactVentas
            {
                IdVenta_Origen = sale.SaleId,
                IdTiempo       = sale.SaleDate.Date.ToIdTiempo(),
                IdCliente      = sale.CustomerId,
                IdProducto     = sale.ProductId,
                IdFuente       = (int)FuenteDatosEnum.BaseDeDatos,
                Cantidad       = sale.Quantity,
                PrecioUnitario = DwhExtensions.CalculateUnitPrice(sale.Quantity, sale.TotalPrice),
                TotalVenta     = sale.TotalPrice
            });
        }

        private void SafeTransform(string sourceName, Func<IEnumerable<FactVentas>> transformFunc, List<FactVentas> targetList)
        {
            try
            {
                var facts = transformFunc().ToList();
                targetList.AddRange(facts);
                _logger.LogInformation("Hechos de {Source} preparados: {Count} registros", sourceName, facts.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al transformar hechos de {Source}. Se omitirán estos registros.", sourceName);
            }
        }
    }
}
