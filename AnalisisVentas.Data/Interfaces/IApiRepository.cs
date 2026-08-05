using AnalisisVentas.Data.Entities.Api;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IApiRepository
    {
        Task<IEnumerable<ApiProduct>> GetProductsAsync(string baseUrl);
        Task<IEnumerable<ApiCustomer>> GetCustomersAsync(string baseUrl);
    }
}
