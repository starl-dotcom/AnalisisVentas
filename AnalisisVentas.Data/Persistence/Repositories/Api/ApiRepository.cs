using System.Net.Http.Json;
using AnalisisVentas.Data.Entities.Api;
using AnalisisVentas.Data.Interfaces;

namespace AnalisisVentas.Data.Persistence.Repositories.Api
{
    public class ApiRepository : IApiRepository
    {
        private readonly HttpClient _httpClient;

        public ApiRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<ApiProduct>> GetProductsAsync(string baseUrl)
        {
            var result = await _httpClient.GetFromJsonAsync<List<ApiProduct>>($"{baseUrl}/api/products");
            return result ?? new List<ApiProduct>();
        }

        public async Task<IEnumerable<ApiCustomer>> GetCustomersAsync(string baseUrl)
        {
            var result = await _httpClient.GetFromJsonAsync<List<ApiCustomer>>($"{baseUrl}/api/customers");
            return result ?? new List<ApiCustomer>();
        }
    }
}
