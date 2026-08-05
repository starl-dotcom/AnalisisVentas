using Microsoft.EntityFrameworkCore;
using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Data.Context
{
    public class DbAnalisisContext : DbContext
    {
        public DbAnalisisContext(DbContextOptions<DbAnalisisContext> options) : base(options) { }

       
        public DbSet<Cliente>      Clientes      { get; set; }
        public DbSet<Producto>     Productos     { get; set; }
        public DbSet<Categoria>    Categoria     { get; set; }
        public DbSet<TipoFuente>   TipoFuente    { get; set; }
        public DbSet<FuenteDato>   FuenteDatos   { get; set; }
        public DbSet<Venta>        Ventas        { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Clientes
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Cliente>().HasKey(c => c.IdCliente);
            modelBuilder.Entity<Cliente>().Property(c => c.IdCliente).ValueGeneratedNever();

            // Productos 
            modelBuilder.Entity<Producto>().ToTable("Productos");
            modelBuilder.Entity<Producto>().HasKey(p => p.IdProducto);
            modelBuilder.Entity<Producto>().Property(p => p.IdProducto).ValueGeneratedNever();
            modelBuilder.Entity<Producto>().Property(p => p.Precio).HasColumnType("decimal(18,2)");

            // Categoria
            modelBuilder.Entity<Categoria>().ToTable("Categoria");
            modelBuilder.Entity<Categoria>().HasKey(c => c.IdCategoria);
            modelBuilder.Entity<Categoria>().Property(c => c.IdCategoria).ValueGeneratedOnAdd();

            // TipoFuente
            modelBuilder.Entity<TipoFuente>().ToTable("TipoFuente");
            modelBuilder.Entity<TipoFuente>().HasKey(t => t.IdTipoFuente);
            modelBuilder.Entity<TipoFuente>().Property(t => t.IdTipoFuente).ValueGeneratedOnAdd();

            // FuenteDatos
            modelBuilder.Entity<FuenteDato>().ToTable("FuenteDatos");
            modelBuilder.Entity<FuenteDato>().HasKey(f => f.IdFuente);
            modelBuilder.Entity<FuenteDato>().Property(f => f.IdFuente).ValueGeneratedOnAdd();

            // Venta
            modelBuilder.Entity<Venta>().ToTable("Venta");
            modelBuilder.Entity<Venta>().HasKey(v => v.IdVenta);
            modelBuilder.Entity<Venta>().Property(v => v.Fecha).HasColumnType("date");

            // DetalleVenta
            modelBuilder.Entity<DetalleVenta>().ToTable("DetalleVenta");
            modelBuilder.Entity<DetalleVenta>().HasKey(d => d.IdDetalle);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.PrecioUnitario).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<DetalleVenta>().Property(d => d.Total).HasColumnType("decimal(18,2)");

            base.OnModelCreating(modelBuilder);
        }
    }
}
