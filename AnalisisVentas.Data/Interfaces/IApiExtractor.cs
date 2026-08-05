using AnalisisVentas.Data.Entities.Api;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IApiExtractor : IExtractor<(IEnumerable<ApiProduct> Products, IEnumerable<ApiCustomer> Customers)>
    {
        Task<IEnumerable<ApiProduct>> ExtractProductsAsync();
        Task<IEnumerable<ApiCustomer>> ExtractCustomersAsync();
    }
}
