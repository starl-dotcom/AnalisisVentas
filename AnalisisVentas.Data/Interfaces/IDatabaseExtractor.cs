using AnalisisVentas.Data.DTOs;
using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IDatabaseExtractor : IExtractor<DbExtractionResult>
    {
        Task<IEnumerable<HistoricalSale>> ExtractHistoricalSalesAsync();
        Task<IEnumerable<Cliente>> ExtractClientesAsync();
        Task<IEnumerable<Producto>> ExtractProductosAsync();
        Task<IEnumerable<Categoria>> ExtractCategoriasAsync();
    }
}
