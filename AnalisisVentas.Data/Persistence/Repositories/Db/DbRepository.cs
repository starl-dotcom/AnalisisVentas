using Microsoft.EntityFrameworkCore;
using AnalisisVentas.Data.Context;
using AnalisisVentas.Data.Entities.Db;
using AnalisisVentas.Data.Interfaces;

namespace AnalisisVentas.Data.Persistence.Repositories.Db
{
    public class DbRepository : IDbRepository
    {
        private readonly DbAnalisisContext _context;

        public DbRepository(DbAnalisisContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HistoricalSale>> GetHistoricalSalesAsync()
        {
            return await (from v in _context.Ventas
                          join dv in _context.DetallesVenta on v.IdVenta equals dv.IdVenta
                          select new HistoricalSale
                          {
                              SaleId = v.IdVenta,
                              CustomerId = v.IdCliente,
                              ProductId = dv.IdProducto,
                              Quantity = dv.Cantidad,
                              TotalPrice = dv.Total,
                              SaleDate = v.Fecha
                          }).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Cliente>> GetClientesAsync()
            => await _context.Clientes.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Producto>> GetProductosAsync()
            => await _context.Productos.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Venta>> GetVentasAsync()
            => await _context.Ventas.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<DetalleVenta>> GetDetallesVentaAsync()
            => await _context.DetallesVenta.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Categoria>> GetCategoriasAsync()
            => await _context.Categoria.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<FuenteDato>> GetFuentesDatosAsync()
            => await _context.FuenteDatos.AsNoTracking().ToListAsync();
    }
}
