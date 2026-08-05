using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IDatabaseExtractor : IExtractor<IEnumerable<HistoricalSale>>
    {
        Task<IEnumerable<HistoricalSale>> ExtractHistoricalSalesAsync();
    }
}
