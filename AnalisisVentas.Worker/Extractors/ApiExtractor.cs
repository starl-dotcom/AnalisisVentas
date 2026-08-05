using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Entities.Api;

namespace AnalisisVentas.Worker.Extractors
{
    public class ApiExtractor : IApiExtractor
    {
        private readonly IApiRepository _apiRepository;
        private readonly ILogger<ApiExtractor> _logger;
        private readonly string _baseUrl;

        public ApiExtractor(IApiRepository apiRepository, ILogger<ApiExtractor> logger, IConfiguration configuration)
        {
            _apiRepository = apiRepository;
            _logger = logger;
            _baseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5151";
        }

        public async Task<IEnumerable<ApiProduct>> ExtractProductsAsync()
        {
            _logger.LogInformation("Consumiendo API REST: {Url}/api/products", _baseUrl);
            try
            {
                var response = await _apiRepository.GetProductsAsync(_baseUrl);
                var list = response.ToList();
                _logger.LogInformation("Extraídos {Count} productos desde la API REST", list.Count);
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consumir /api/products de la API REST");
                return Enumerable.Empty<ApiProduct>();
            }
        }

        public async Task<IEnumerable<ApiCustomer>> ExtractCustomersAsync()
        {
            _logger.LogInformation("Consumiendo API REST: {Url}/api/customers", _baseUrl);
            try
            {
                var response = await _apiRepository.GetCustomersAsync(_baseUrl);
                var list = response.ToList();
                _logger.LogInformation("Extraídos {Count} clientes desde la API REST", list.Count);
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consumir /api/customers de la API REST");
                return Enumerable.Empty<ApiCustomer>();
            }
        }

        public async Task<(IEnumerable<ApiProduct> Products, IEnumerable<ApiCustomer> Customers)> ExtractAllAsync()
        {
            _logger.LogInformation("--- Extrayendo Datos desde la API REST ---");
            var productsTask  = ExtractProductsAsync();
            var customersTask = ExtractCustomersAsync();

            await Task.WhenAll(productsTask, customersTask);

            return (await productsTask, await customersTask);
        }
    }
}
