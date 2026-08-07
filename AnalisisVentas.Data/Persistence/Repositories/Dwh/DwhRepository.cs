using Microsoft.EntityFrameworkCore;
using AnalisisVentas.Data.Context;
using AnalisisVentas.Data.Entities.Dwh.Dimensions;
using AnalisisVentas.Data.Entities.Dwh.Facts;
using AnalisisVentas.Data.Interfaces;

namespace AnalisisVentas.Data.Persistence.Repositories.Dwh
{
    public class DwhRepository : IDwhRepository
    {
        private readonly DbDwhContext _context;

        public DwhRepository(DbDwhContext context)
        {
            _context = context;
        }

        public async Task SaveDimFuenteAsync(IEnumerable<DimFuente> dimFuentes)
        {
            var existingIds = await _context.DimFuentes.Select(f => f.IdFuente).ToListAsync();
            var newFuentes = dimFuentes.Where(f => !existingIds.Contains(f.IdFuente)).ToList();

            if (newFuentes.Any())
            {
                await _context.DimFuentes.AddRangeAsync(newFuentes);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SaveDimClienteAsync(IEnumerable<DimCliente> dimClientes)
        {
            var existingMap = await _context.DimClientes.ToDictionaryAsync(c => c.IdCliente);

            foreach (var cliente in dimClientes)
            {
                if (existingMap.TryGetValue(cliente.IdCliente, out var existing))
                {
                    existing.NombreCliente = cliente.NombreCliente;
                    existing.Email = cliente.Email;
                    existing.Pais = cliente.Pais;
                    existing.Ciudad = cliente.Ciudad;
                }
                else
                {
                    await _context.DimClientes.AddAsync(cliente);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task SaveDimProductoAsync(IEnumerable<DimProducto> dimProductos)
        {
            var existingMap = await _context.DimProductos.ToDictionaryAsync(p => p.IdProducto);

            foreach (var producto in dimProductos)
            {
                if (existingMap.TryGetValue(producto.IdProducto, out var existing))
                {
                    existing.NombreProducto = producto.NombreProducto;
                    existing.Categoria = producto.Categoria;
                    existing.PrecioUnitarioActual = producto.PrecioUnitarioActual;
                }
                else
                {
                    await _context.DimProductos.AddAsync(producto);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task SaveDimTiempoAsync(IEnumerable<DimTiempo> dimTiempos)
        {
            var existingIds = await _context.DimTiempos.Select(t => t.IdTiempo).ToListAsync();
            var newTiempos = dimTiempos.Where(t => !existingIds.Contains(t.IdTiempo)).ToList();

            if (newTiempos.Any())
            {
                await _context.DimTiempos.AddRangeAsync(newTiempos);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SaveFactVentasAsync(IEnumerable<FactVentas> factVentas)
        {
            if (factVentas.Any())
            {
                await _context.FactVentas.AddRangeAsync(factVentas);
                await _context.SaveChangesAsync();
            }
        }
    }
}
