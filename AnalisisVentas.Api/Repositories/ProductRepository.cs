using AnalisisVentas.Api.Models;

namespace AnalisisVentas.Api.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsAsync();
    }

    public class ProductRepository : IProductRepository
    {
        public Task<IEnumerable<Product>> GetProductsAsync()
        {
            var products = new List<Product>
            {
                new Product { IdProducto = 101, Nombre = "Laptop Pro 15", Categoria = "Electrónica", Precio = 1299.99m, Existencias = 25 },
                new Product { IdProducto = 102, Nombre = "Smartphone Galaxy X", Categoria = "Electrónica", Precio = 899.50m, Existencias = 50 },
                new Product { IdProducto = 103, Nombre = "Audífonos Bluetooth Wireless", Categoria = "Accesorios", Precio = 149.00m, Existencias = 100 },
                new Api.Models.Product { IdProducto = 104, Nombre = "Monitor LED 27 pulgadas", Categoria = "Monitores", Precio = 349.99m, Existencias = 15 },
                new Api.Models.Product { IdProducto = 105, Nombre = "Teclado Mecánico RGB", Categoria = "Periféricos", Precio = 89.90m, Existencias = 40 }
            };

            return Task.FromResult<IEnumerable<Product>>(products);
        }
    }
}
