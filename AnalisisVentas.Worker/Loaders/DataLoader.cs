using System.Text.Json;
using AnalisisVentas.Data.Context;
using AnalisisVentas.Data.Entities.Csv;
using AnalisisVentas.Data.Entities.Api;
using AnalisisVentas.Data.Entities.Db;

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
            (IEnumerable<Customer> Customers, IEnumerable<Product> Products, IEnumerable<Order> Orders, IEnumerable<OrderDetail> Details) csvData,
            (IEnumerable<ApiProduct> Products, IEnumerable<ApiCustomer> Customers) apiData,
            (IEnumerable<HistoricalSale> Sales, IEnumerable<Cliente> Clientes, IEnumerable<Producto> Productos, IEnumerable<Categoria> Categorias) dbData)
        {
            _logger.LogInformation("--- Guardando Datos Extraídos en Archivos de Staging ---");

            var options = new JsonSerializerOptions { WriteIndented = true };

            // 1. Guardar Datos de CSV
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_csv_customers.json"), JsonSerializer.Serialize(csvData.Customers, options));
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_csv_products.json"), JsonSerializer.Serialize(csvData.Products, options));
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_csv_orders.json"), JsonSerializer.Serialize(csvData.Orders, options));
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_csv_order_details.json"), JsonSerializer.Serialize(csvData.Details, options));

            // 2. Guardar Datos de API REST
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_api_products.json"), JsonSerializer.Serialize(apiData.Products, options));
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_api_customers.json"), JsonSerializer.Serialize(apiData.Customers, options));

            // 3. Guardar Datos de BD Relacional Externa
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_db_historical_sales.json"), JsonSerializer.Serialize(dbData.Sales, options));
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_db_clientes.json"), JsonSerializer.Serialize(dbData.Clientes, options));
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_db_productos.json"), JsonSerializer.Serialize(dbData.Productos, options));
            await File.WriteAllTextAsync(Path.Combine(_stagingFolderPath, "staging_db_categorias.json"), JsonSerializer.Serialize(dbData.Categorias, options));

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

            string jsonSummary = JsonSerializer.Serialize(stagingSummary, options);
            string summaryFilePath = Path.Combine(_stagingFolderPath, "staging_summary.json");
            await File.WriteAllTextAsync(summaryFilePath, jsonSummary);

            _logger.LogInformation("Todos los datasets de las 3 fuentes guardados exitosamente en Staging ({Path})", _stagingFolderPath);
        }
    }
}
