using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Entities.Csv;

namespace AnalisisVentas.Worker.Extractors
{
    public class CsvExtractor : ICsvExtractor
    {
        private readonly IFileReaderRepository _fileReaderRepository;
        private readonly ILogger<CsvExtractor> _logger;
        private readonly string _basePath;

        public CsvExtractor(IFileReaderRepository fileReaderRepository, ILogger<CsvExtractor> logger, IConfiguration configuration)
        {
            _fileReaderRepository = fileReaderRepository;
            _logger = logger;
            string relativePath = configuration["CsvSettings:BasePath"] ?? "Data/csv";
            _basePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath));
        }

        public Task<IEnumerable<T>> ReadFileAsync<T>(string filePath) where T : class
        {
            return _fileReaderRepository.ReadFileAsync<T>(filePath);
        }

        public Task<IEnumerable<T>> ExtractFileAsync<T>(string fileName) where T : class
        {
            string filePath = Path.Combine(_basePath, fileName);
            _logger.LogInformation("Leyendo archivo CSV: {FileName}", fileName);
            return ReadFileAsync<T>(filePath);
        }

        public async Task<(IEnumerable<Customer> Customers, IEnumerable<Product> Products, IEnumerable<Order> Orders, IEnumerable<OrderDetail> Details)> ExtractAllAsync()
        {
            _logger.LogInformation("--- Extrayendo Datos desde Archivos CSV ---");

            var customers = await ExtractFileAsync<Customer>("customers.csv");
            var products  = await ExtractFileAsync<Product>("products.csv");
            var orders    = await ExtractFileAsync<Order>("orders.csv");
            var details   = await ExtractFileAsync<OrderDetail>("order_details.csv");

            _logger.LogInformation("CSV — Clientes: {C}, Productos: {P}, Órdenes: {O}, Detalles: {D}",
                customers.Count(), products.Count(), orders.Count(), details.Count());

            return (customers, products, orders, details);
        }
    }
}
