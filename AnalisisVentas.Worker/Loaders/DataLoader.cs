using System.Text.Json;
using AnalisisVentas.Data.Context;
using AnalisisVentas.Data.DTOs;

namespace AnalisisVentas.Worker.Loaders
{
    public class DataLoader
    {
        private readonly DbAnalisisContext _context;
        private readonly ILogger<DataLoader> _logger;
        private readonly string _stagingFolderPath;

        public DataLoader(DbAnalisisContext context, ILogger<DataLoader> logger)
        {
            _context = context;
            _logger = logger;
            _stagingFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Staging");
            Directory.CreateDirectory(_stagingFolderPath);
        }

        public async Task SaveStagingFilesAsync(
            CsvExtractionResult csvData,
            ApiExtractionResult apiData,
            DbExtractionResult dbData)
        {
            _logger.LogInformation("--- Guardando Datos Extraídos en Archivos de Staging ---");

            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };

                // 1. Guardar Datos de CSV
                await SaveJsonFileAsync("staging_csv_customers.json", csvData.Customers, options);
                await SaveJsonFileAsync("staging_csv_products.json", csvData.Products, options);
                await SaveJsonFileAsync("staging_csv_orders.json", csvData.Orders, options);
                await SaveJsonFileAsync("staging_csv_order_details.json", csvData.Details, options);

                // 2. Guardar Datos de API REST
                await SaveJsonFileAsync("staging_api_products.json", apiData.Products, options);
                await SaveJsonFileAsync("staging_api_customers.json", apiData.Customers, options);

                // 3. Guardar Datos de BD Relacional Externa
                await SaveJsonFileAsync("staging_db_historical_sales.json", dbData.Sales, options);
                await SaveJsonFileAsync("staging_db_clientes.json", dbData.Clientes, options);
                await SaveJsonFileAsync("staging_db_productos.json", dbData.Productos, options);
                await SaveJsonFileAsync("staging_db_categorias.json", dbData.Categorias, options);

                // 4. Guardar Resumen de Metadatos de Staging
                var stagingSummary = new
                {
                    FechaExtraccion = DateTime.Now,
                    Csv = new
                    {
                        Clientes = csvData.Customers.Count(),
                        Productos = csvData.Products.Count(),
                        Ordenes = csvData.Orders.Count(),
                        Detalles = csvData.Details.Count()
                    },
                    ApiRest = new
                    {
                        ProductosActualizados = apiData.Products.Count(),
                        ClientesActualizados = apiData.Customers.Count()
                    },
                    BdExterna = new
                    {
                        VentasHistoricas = dbData.Sales.Count(),
                        Clientes = dbData.Clientes.Count(),
                        Productos = dbData.Productos.Count(),
                        Categorias = dbData.Categorias.Count()
                    }
                };

                await SaveJsonFileAsync("staging_summary.json", stagingSummary, options);

                _logger.LogInformation("Todos los datasets de las 3 fuentes guardados exitosamente en Staging ({Path})", _stagingFolderPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar archivos de Staging en disco. El proceso continuará hacia la carga del DWH.");
            }
        }

        private Task SaveJsonFileAsync(string fileName, object data, JsonSerializerOptions options)
        {
            string filePath = Path.Combine(_stagingFolderPath, fileName);
            return File.WriteAllTextAsync(filePath, JsonSerializer.Serialize(data, options));
        }
    }
}
