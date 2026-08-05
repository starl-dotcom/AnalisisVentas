using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Worker.Extractors
{
    public class DatabaseExtractor : IDatabaseExtractor
    {
        private readonly IDbRepository _dbRepository;
        private readonly ILogger<DatabaseExtractor> _logger;

        public DatabaseExtractor(IDbRepository dbRepository, ILogger<DatabaseExtractor> logger)
        {
            _dbRepository = dbRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<HistoricalSale>> ExtractHistoricalSalesAsync()
        {
            _logger.LogInformation("--- Extrayendo Datos desde BD Relacional Externa ---");
            try
            {
                var sales = (await _dbRepository.GetHistoricalSalesAsync()).ToList();

                _logger.LogInformation("Extraídos {Count} registros históricos desde la Base de Datos Relacional", sales.Count);
                return sales;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer datos desde la Base de Datos Relacional");
                return Enumerable.Empty<HistoricalSale>();
            }
        }

        public Task<IEnumerable<HistoricalSale>> ExtractAllAsync()
        {
            return ExtractHistoricalSalesAsync();
        }
    }
}
