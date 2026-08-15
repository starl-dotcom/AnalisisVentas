using AnalisisVentas.Data.Entities.Csv;
using AnalisisVentas.Data.Entities.Api;
using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Data.DTOs
{
    public enum FuenteDatosEnum
    {
        Csv = 1,
        Api = 2,
        BaseDeDatos = 3
    }

    // Resultado tipado de la extracción de archivos CSV
    public class CsvExtractionResult
    {
        public IEnumerable<Customer> Customers { get; set; } = Enumerable.Empty<Customer>();
        public IEnumerable<Product> Products { get; set; } = Enumerable.Empty<Product>();
        public IEnumerable<Order> Orders { get; set; } = Enumerable.Empty<Order>();
        public IEnumerable<OrderDetail> Details { get; set; } = Enumerable.Empty<OrderDetail>();
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessage { get; set; }
    }

    // Resultado tipado de la extracción de la API REST externa
    public class ApiExtractionResult
    {
        public IEnumerable<ApiProduct> Products { get; set; } = Enumerable.Empty<ApiProduct>();
        public IEnumerable<ApiCustomer> Customers { get; set; } = Enumerable.Empty<ApiCustomer>();
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessage { get; set; }
    }

    // Resultado tipado de la extracción de la Base de Datos Relacional
    public class DbExtractionResult
    {
        public IEnumerable<HistoricalSale> Sales { get; set; } = Enumerable.Empty<HistoricalSale>();
        public IEnumerable<Cliente> Clientes { get; set; } = Enumerable.Empty<Cliente>();
        public IEnumerable<Producto> Productos { get; set; } = Enumerable.Empty<Producto>();
        public IEnumerable<Categoria> Categorias { get; set; } = Enumerable.Empty<Categoria>();
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessage { get; set; }
    }
}
