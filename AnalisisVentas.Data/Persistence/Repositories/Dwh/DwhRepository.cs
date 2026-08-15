using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using AnalisisVentas.Data.Context;
using AnalisisVentas.Data.Entities.Dwh.Dimensions;
using AnalisisVentas.Data.Entities.Dwh.Facts;
using AnalisisVentas.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace AnalisisVentas.Data.Persistence.Repositories.Dwh
{
    public class DwhRepository : IDwhRepository
    {
        private readonly DbDwhContext _context;
        private readonly ILogger<DwhRepository> _logger;

        public DwhRepository(DbDwhContext context, ILogger<DwhRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            _logger.LogInformation("Iniciando transacción global para el ciclo Clear + Load del DWH...");
            return await _context.Database.BeginTransactionAsync();
        }

        // Limpia todas las tablas del DWH en orden jerárquico:
        // primero Fact_Ventas, luego las dimensiones
        public async Task ClearDataWarehouseAsync()
        {
            _logger.LogInformation("Limpiando tablas del Data Warehouse antes de la carga...");

            try
            {
                const string sqlScript = @"
                    DELETE FROM Fact_Ventas;
                    DBCC CHECKIDENT ('Fact_Ventas', RESEED, 0);
                    DELETE FROM Dim_Tiempo;
                    DELETE FROM Dim_Producto;
                    DELETE FROM Dim_Cliente;
                    DELETE FROM Dim_Fuente;";

                await _context.Database.ExecuteSqlRawAsync(sqlScript);

                _logger.LogInformation("Limpieza del Data Warehouse completada. Tablas listas para recarga.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al ejecutar la limpieza del Data Warehouse");
                throw;
            }
        }

        public Task SaveDimFuenteAsync(IEnumerable<DimFuente> dimFuentes)
            => SaveRangeAsync(_context.DimFuentes, dimFuentes);

        public Task SaveDimClienteAsync(IEnumerable<DimCliente> dimClientes)
            => SaveRangeAsync(_context.DimClientes, dimClientes);

        public Task SaveDimProductoAsync(IEnumerable<DimProducto> dimProductos)
            => SaveRangeAsync(_context.DimProductos, dimProductos);

        public Task SaveDimTiempoAsync(IEnumerable<DimTiempo> dimTiempos)
            => SaveRangeAsync(_context.DimTiempos, dimTiempos);

        private async Task SaveRangeAsync<T>(DbSet<T> dbSet, IEnumerable<T> entities) where T : class
        {
            var list = entities.ToList();
            if (list.Any())
            {
                await dbSet.AddRangeAsync(list);
                await _context.SaveChangesAsync();
                _context.ChangeTracker.Clear();
            }
        }

        public async Task SaveFactVentasAsync(IEnumerable<FactVentas> factVentas)
        {
            var lista = factVentas.ToList();
            if (lista.Any())
            {
                // Insertar en lotes de 1000 para evitar timeouts con grandes volúmenes
                const int batchSize = 1000;
                for (int i = 0; i < lista.Count; i += batchSize)
                {
                    var batch = lista.Skip(i).Take(batchSize);
                    await _context.FactVentas.AddRangeAsync(batch);
                    await _context.SaveChangesAsync();
                    _context.ChangeTracker.Clear(); // Liberar memoria del tracker
                }
            }
        }
    }
}
