using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IDatabaseExtractor : IExtractor<(IEnumerable<HistoricalSale> Sales, IEnumerable<Cliente> Clientes, IEnumerable<Producto> Productos, IEnumerable<Categoria> Categorias)>
    {
        Task<IEnumerable<HistoricalSale>> ExtractHistoricalSalesAsync();
        Task<IEnumerable<Cliente>> ExtractClientesAsync();
        Task<IEnumerable<Producto>> ExtractProductosAsync();
        Task<IEnumerable<Categoria>> ExtractCategoriasAsync();
    }
}
