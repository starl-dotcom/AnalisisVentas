using AnalisisVentas.Data.DTOs;
using AnalisisVentas.Data.Entities.Api;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IApiExtractor : IExtractor<ApiExtractionResult>
    {
        Task<IEnumerable<ApiProduct>> ExtractProductsAsync();
        Task<IEnumerable<ApiCustomer>> ExtractCustomersAsync();
    }
}
