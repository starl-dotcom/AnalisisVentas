using AnalisisVentas.Data.Entities.Dwh.Dimensions;
using AnalisisVentas.Data.Entities.Dwh.Facts;
using Microsoft.EntityFrameworkCore.Storage;

namespace AnalisisVentas.Data.Interfaces
{
    public interface IDwhRepository
    {
        Task<IDbContextTransaction> BeginTransactionAsync();

        // Limpia todas las tablas del DWH en orden jerárquico (Facts → Dims)
        Task ClearDataWarehouseAsync();

        Task SaveDimFuenteAsync(IEnumerable<DimFuente> dimFuentes);
        Task SaveDimClienteAsync(IEnumerable<DimCliente> dimClientes);
        Task SaveDimProductoAsync(IEnumerable<DimProducto> dimProductos);
        Task SaveDimTiempoAsync(IEnumerable<DimTiempo> dimTiempos);
        Task SaveFactVentasAsync(IEnumerable<FactVentas> factVentas);
    }
}
