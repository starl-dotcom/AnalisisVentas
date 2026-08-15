using Microsoft.Extensions.Options;
using AnalisisVentas.Data.DTOs;
using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Entities.Api;

namespace AnalisisVentas.Worker.Extractors
{
    public class ApiExtractor : IApiExtractor
    {
        private readonly IApiRepository _apiRepository;
        private readonly ILogger<ApiExtractor> _logger;
        private readonly string _baseUrl;

        public ApiExtractor(IApiRepository apiRepository, ILogger<ApiExtractor> logger, IOptions<ApiSettings> apiSettings)
        {
            _apiRepository = apiRepository;
            _logger = logger;

            if (string.IsNullOrWhiteSpace(apiSettings.Value.BaseUrl))
                throw new InvalidOperationException(
                    "La configuración 'ApiSettings:BaseUrl' es obligatoria. " +
                    "Verifique que esté definida en appsettings.json.");

            _baseUrl = apiSettings.Value.BaseUrl;
        }

        public Task<IEnumerable<ApiProduct>> ExtractProductsAsync()
            => SafeApiCallAsync(() => _apiRepository.GetProductsAsync(_baseUrl), "api/products", "productos");

        public Task<IEnumerable<ApiCustomer>> ExtractCustomersAsync()
            => SafeApiCallAsync(() => _apiRepository.GetCustomersAsync(_baseUrl), "api/customers", "clientes");

        private async Task<IEnumerable<T>> SafeApiCallAsync<T>(Func<Task<IEnumerable<T>>> apiCall, string endpoint, string entityName)
        {
            _logger.LogInformation("Consumiendo API REST: {Url}/{Endpoint}", _baseUrl, endpoint);
            try
            {
                var response = await apiCall();
                var list = response.ToList();
                _logger.LogInformation("Extraídos {Count} {EntityName} desde la API REST", list.Count, entityName);
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consumir /{Endpoint} de la API REST", endpoint);
                return Enumerable.Empty<T>();
            }
        }

        public async Task<ApiExtractionResult> ExtractAllAsync()
        {
            _logger.LogInformation("--- Extrayendo Datos desde la API REST ---");
            try
            {
                var productsTask  = ExtractProductsAsync();
                var customersTask = ExtractCustomersAsync();

                await Task.WhenAll(productsTask, customersTask);

                return new ApiExtractionResult
                {
                    Products  = await productsTask,
                    Customers = await customersTask,
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico en la extracción desde la API REST.");
                return new ApiExtractionResult
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}
