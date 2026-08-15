using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IDbRepository
    {
        Task<IEnumerable<HistoricalSale>> GetHistoricalSalesAsync();
        Task<IEnumerable<Cliente>> GetClientesAsync();
        Task<IEnumerable<Producto>> GetProductosAsync();
        Task<IEnumerable<Categoria>> GetCategoriasAsync();
    }
}
