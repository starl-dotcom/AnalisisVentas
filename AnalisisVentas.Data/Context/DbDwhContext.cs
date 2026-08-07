using Microsoft.EntityFrameworkCore;
using AnalisisVentas.Data.Entities.Dwh.Dimensions;
using AnalisisVentas.Data.Entities.Dwh.Facts;

namespace AnalisisVentas.Data.Context
{
    public class DbDwhContext : DbContext
    {
        public DbDwhContext(DbContextOptions<DbDwhContext> options) : base(options) { }

        public DbSet<DimCliente>  DimClientes  { get; set; }
        public DbSet<DimProducto> DimProductos { get; set; }
        public DbSet<DimFuente>   DimFuentes   { get; set; }
        public DbSet<DimTiempo>   DimTiempos   { get; set; }
        public DbSet<FactVentas>  FactVentas   { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Dim_Cliente
            modelBuilder.Entity<DimCliente>().ToTable("Dim_Cliente");
            modelBuilder.Entity<DimCliente>().HasKey(c => c.IdCliente);
            modelBuilder.Entity<DimCliente>().Property(c => c.IdCliente).ValueGeneratedNever();

            // Dim_Producto
            modelBuilder.Entity<DimProducto>().ToTable("Dim_Producto");
            modelBuilder.Entity<DimProducto>().HasKey(p => p.IdProducto);
            modelBuilder.Entity<DimProducto>().Property(p => p.IdProducto).ValueGeneratedNever();
            modelBuilder.Entity<DimProducto>().Property(p => p.PrecioUnitarioActual).HasColumnType("decimal(18,2)");

            // Dim_Fuente
            modelBuilder.Entity<DimFuente>().ToTable("Dim_Fuente");
            modelBuilder.Entity<DimFuente>().HasKey(f => f.IdFuente);
            modelBuilder.Entity<DimFuente>().Property(f => f.IdFuente).ValueGeneratedNever();

            // Dim_Tiempo
            modelBuilder.Entity<DimTiempo>().ToTable("Dim_Tiempo");
            modelBuilder.Entity<DimTiempo>().HasKey(t => t.IdTiempo);
            modelBuilder.Entity<DimTiempo>().Property(t => t.IdTiempo).ValueGeneratedNever();
            modelBuilder.Entity<DimTiempo>().Property(t => t.Fecha).HasColumnType("date");

            // Fact_Ventas
            modelBuilder.Entity<FactVentas>().ToTable("Fact_Ventas");
            modelBuilder.Entity<FactVentas>().HasKey(f => f.IdFactVenta);
            modelBuilder.Entity<FactVentas>().Property(f => f.IdFactVenta).ValueGeneratedOnAdd();
            modelBuilder.Entity<FactVentas>().Property(f => f.PrecioUnitario).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<FactVentas>().Property(f => f.TotalVenta).HasColumnType("decimal(18,2)");

            base.OnModelCreating(modelBuilder);
        }
    }
}
