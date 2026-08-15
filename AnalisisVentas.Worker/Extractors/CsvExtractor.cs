using Microsoft.Extensions.Options;
using AnalisisVentas.Data.DTOs;
using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Entities.Csv;

namespace AnalisisVentas.Worker.Extractors
{
    public class CsvExtractor : ICsvExtractor
    {
        private readonly IFileReaderRepository _fileReaderRepository;
        private readonly ILogger<CsvExtractor> _logger;
        private readonly string _basePath;

        public CsvExtractor(IFileReaderRepository fileReaderRepository, ILogger<CsvExtractor> logger, IOptions<CsvSettings> csvSettings)
        {
            _fileReaderRepository = fileReaderRepository;
            _logger = logger;
            string relativePath = csvSettings.Value.BasePath;
            _basePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath));
        }

        public Task<IEnumerable<T>> ReadFileAsync<T>(string filePath) where T : class
        {
            return _fileReaderRepository.ReadFileAsync<T>(filePath);
        }

        public async Task<IEnumerable<T>> ExtractFileAsync<T>(string fileName) where T : class
        {
            string filePath = Path.Combine(_basePath, fileName);
            _logger.LogInformation("Leyendo archivo CSV: {FileName}", fileName);
            try
            {
                return await ReadFileAsync<T>(filePath);
            }
            catch (FileNotFoundException)
            {
                _logger.LogWarning("Archivo CSV no encontrado: {FilePath}. Se continúa con lista vacía.", filePath);
                return Enumerable.Empty<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al leer el archivo CSV: {FileName}", fileName);
                return Enumerable.Empty<T>();
            }
        }

        public async Task<CsvExtractionResult> ExtractAllAsync()
        {
            _logger.LogInformation("--- Extrayendo Datos desde Archivos CSV ---");

            try
            {
                var customers = await ExtractFileAsync<Customer>("customers.csv");
                var products  = await ExtractFileAsync<Product>("products.csv");
                var orders    = await ExtractFileAsync<Order>("orders.csv");
                var details   = await ExtractFileAsync<OrderDetail>("order_details.csv");

                _logger.LogInformation("CSV — Clientes: {C}, Productos: {P}, Órdenes: {O}, Detalles: {D}",
                    customers.Count(), products.Count(), orders.Count(), details.Count());

                return new CsvExtractionResult
                {
                    Customers = customers,
                    Products  = products,
                    Orders    = orders,
                    Details   = details,
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico en la extracción CSV.");
                return new CsvExtractionResult
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}
