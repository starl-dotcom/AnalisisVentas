using AnalisisVentas.Data.Entities.Dwh.Dimensions;
using AnalisisVentas.Data.Entities.Dwh.Facts;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IDwhRepository
    {
        Task SaveDimFuenteAsync(IEnumerable<DimFuente> dimFuentes);
        Task SaveDimClienteAsync(IEnumerable<DimCliente> dimClientes);
        Task SaveDimProductoAsync(IEnumerable<DimProducto> dimProductos);
        Task SaveDimTiempoAsync(IEnumerable<DimTiempo> dimTiempos);
        Task SaveFactVentasAsync(IEnumerable<FactVentas> factVentas);
    }
}
