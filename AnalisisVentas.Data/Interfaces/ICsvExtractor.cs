using AnalisisVentas.Data.Entities.Csv;

namespace AnalisisVentas.Data.Interfaces
{
    public interface ICsvExtractor : IExtractor<(IEnumerable<Customer> Customers, IEnumerable<Product> Products, IEnumerable<Order> Orders, IEnumerable<OrderDetail> Details)>
    {
        Task<IEnumerable<T>> ExtractFileAsync<T>(string fileName) where T : class;
        Task<IEnumerable<T>> ReadFileAsync<T>(string filePath) where T : class;
    }
}
