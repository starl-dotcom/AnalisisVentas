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
            try
            {
                var sales = (await _dbRepository.GetHistoricalSalesAsync()).ToList();
                _logger.LogInformation("Extraídos {Count} registros históricos desde la Base de Datos Relacional", sales.Count);
                return sales;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer ventas históricas desde la BD");
                return Enumerable.Empty<HistoricalSale>();
            }
        }

        public async Task<IEnumerable<Cliente>> ExtractClientesAsync()
        {
            try
            {
                var clientes = (await _dbRepository.GetClientesAsync()).ToList();
                _logger.LogInformation("Extraídos {Count} clientes reales desde la Base de Datos Relacional", clientes.Count);
                return clientes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer clientes desde la BD");
                return Enumerable.Empty<Cliente>();
            }
        }

        public async Task<IEnumerable<Producto>> ExtractProductosAsync()
        {
            try
            {
                var productos = (await _dbRepository.GetProductosAsync()).ToList();
                _logger.LogInformation("Extraídos {Count} productos reales desde la Base de Datos Relacional", productos.Count);
                return productos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer productos desde la BD");
                return Enumerable.Empty<Producto>();
            }
        }

        public async Task<IEnumerable<Categoria>> ExtractCategoriasAsync()
        {
            try
            {
                var categorias = (await _dbRepository.GetCategoriasAsync()).ToList();
                _logger.LogInformation("Extraídas {Count} categorías desde la Base de Datos Relacional", categorias.Count);
                return categorias;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer categorías desde la BD");
                return Enumerable.Empty<Categoria>();
            }
        }

        public async Task<(IEnumerable<HistoricalSale> Sales, IEnumerable<Cliente> Clientes, IEnumerable<Producto> Productos, IEnumerable<Categoria> Categorias)> ExtractAllAsync()
        {
            _logger.LogInformation("--- Extrayendo Datos desde BD Relacional Externa ---");
            var salesTask = ExtractHistoricalSalesAsync();
            var clientesTask = ExtractClientesAsync();
            var productosTask = ExtractProductosAsync();
            var categoriasTask = ExtractCategoriasAsync();

            await Task.WhenAll(salesTask, clientesTask, productosTask, categoriasTask);

            return (await salesTask, await clientesTask, await productosTask, await categoriasTask);
        }
    }
}
