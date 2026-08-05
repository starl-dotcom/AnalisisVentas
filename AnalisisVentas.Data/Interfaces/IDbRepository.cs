using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IDbRepository
    {
        Task<IEnumerable<HistoricalSale>> GetHistoricalSalesAsync();
        Task<IEnumerable<Cliente>> GetClientesAsync();
        Task<IEnumerable<Producto>> GetProductosAsync();
        Task<IEnumerable<Venta>> GetVentasAsync();
        Task<IEnumerable<DetalleVenta>> GetDetallesVentaAsync();
        Task<IEnumerable<Categoria>> GetCategoriasAsync();
        Task<IEnumerable<FuenteDato>> GetFuentesDatosAsync();
    }
}
