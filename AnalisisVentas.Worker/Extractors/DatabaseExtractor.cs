using AnalisisVentas.Data.DTOs;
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

        public Task<IEnumerable<HistoricalSale>> ExtractHistoricalSalesAsync()
            => SafeExtractAsync(() => _dbRepository.GetHistoricalSalesAsync(), "registros históricos");

        public Task<IEnumerable<Cliente>> ExtractClientesAsync()
            => SafeExtractAsync(() => _dbRepository.GetClientesAsync(), "clientes reales");

        public Task<IEnumerable<Producto>> ExtractProductosAsync()
            => SafeExtractAsync(() => _dbRepository.GetProductosAsync(), "productos reales");

        public Task<IEnumerable<Categoria>> ExtractCategoriasAsync()
            => SafeExtractAsync(() => _dbRepository.GetCategoriasAsync(), "categorías");

        private async Task<IEnumerable<T>> SafeExtractAsync<T>(Func<Task<IEnumerable<T>>> fetchFunc, string entityName)
        {
            try
            {
                var data = (await fetchFunc()).ToList();
                _logger.LogInformation("Extraídos {Count} {EntityName} desde la Base de Datos Relacional", data.Count, entityName);
                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer {EntityName} desde la BD", entityName);
                return Enumerable.Empty<T>();
            }
        }

        public async Task<DbExtractionResult> ExtractAllAsync()
        {
            _logger.LogInformation("--- Extrayendo Datos desde BD Relacional Externa ---");

            try
            {
                // Consultas secuenciales seguras para EF Core
                var sales      = await ExtractHistoricalSalesAsync();
                var clientes   = await ExtractClientesAsync();
                var productos  = await ExtractProductosAsync();
                var categorias = await ExtractCategoriasAsync();

                _logger.LogInformation(
                    "Extracción BD completada — Ventas: {V}, Clientes: {C}, Productos: {P}, Categorías: {Cat}",
                    sales.Count(), clientes.Count(), productos.Count(), categorias.Count());

                return new DbExtractionResult
                {
                    Sales      = sales,
                    Clientes   = clientes,
                    Productos  = productos,
                    Categorias = categorias,
                    IsSuccess  = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico en la extracción desde la BD Relacional.");
                return new DbExtractionResult
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}
