using AnalisisVentas.Data.Entities.Dwh.Dimensions;
using AnalisisVentas.Data.Entities.Dwh.Facts;

namespace AnalisisVentas.Data.Persistence.Repositories.Dwh
{
    public class DwhRepository
    {
        public Task SaveDimClienteAsync(IEnumerable<DimCliente> dimClientes)
            => throw new NotImplementedException();

        public Task SaveDimProductoAsync(IEnumerable<DimProducto> dimProductos)
            => throw new NotImplementedException();

        public Task SaveDimTiempoAsync(IEnumerable<DimTiempo> dimTiempos)
            => throw new NotImplementedException();

        public Task SaveDimFuenteAsync(IEnumerable<DimFuente> dimFuentes)
            => throw new NotImplementedException();

        public Task SaveFactVentasAsync(IEnumerable<FactVentas> factVentas)
            => throw new NotImplementedException();
    }
}
