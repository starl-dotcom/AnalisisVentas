using System.Globalization;
using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Entities.Dwh.Dimensions;
using AnalisisVentas.Data.Entities.Csv;
using AnalisisVentas.Data.Entities.Api;
using AnalisisVentas.Data.Entities.Db;

namespace AnalisisVentas.Worker.Loaders
{
    public class DimensionLoader
    {
        private readonly IDwhRepository _dwhRepository;
        private readonly ILogger<DimensionLoader> _logger;

        public DimensionLoader(IDwhRepository dwhRepository, ILogger<DimensionLoader> logger)
        {
            _dwhRepository = dwhRepository;
            _logger = logger;
        }

        public async Task LoadDimensionsAsync(
            (IEnumerable<Customer> Customers, IEnumerable<Product> Products, IEnumerable<Order> Orders, IEnumerable<OrderDetail> Details) csvData,
            (IEnumerable<ApiProduct> Products, IEnumerable<ApiCustomer> Customers) apiData,
            (IEnumerable<HistoricalSale> Sales, IEnumerable<Cliente> Clientes, IEnumerable<Producto> Productos, IEnumerable<Categoria> Categorias) dbData)
        {
            _logger.LogInformation("--- Iniciando Carga de Dimensiones al Data Warehouse (AnalisisVentasDWH) ---");

            var categoriasDict = dbData.Categorias.ToDictionary(c => c.IdCategoria, c => c.Nombre);

            // 1. Cargar Dim_Fuente 
            var fuentes = new List<DimFuente>
            {
                new DimFuente { IdFuente = 1, NombreFuente = "Archivos CSV" },
                new DimFuente { IdFuente = 2, NombreFuente = "API REST Externa" },
                new DimFuente { IdFuente = 3, NombreFuente = "Base de Datos Relacional" }
            };
            await _dwhRepository.SaveDimFuenteAsync(fuentes);
            _logger.LogInformation("Dim_Fuente cargada ({Count} fuentes)", fuentes.Count);

            // 2. Consolidar y Cargar Dim_Cliente (CSV + API + BD)
            var dimClientes = new Dictionary<int, DimCliente>();

            foreach (var c in csvData.Customers)
            {
                string fullName = $"{c.FirstName} {c.LastName}".Trim();
                dimClientes[c.CustomerID] = new DimCliente
                {
                    IdCliente = c.CustomerID,
                    NombreCliente = string.IsNullOrWhiteSpace(fullName) ? "Cliente Desconocido" : fullName,
                    Email = c.Email,
                    Pais = c.Country,
                    Ciudad = c.City
                };
            }

            foreach (var c in apiData.Customers)
            {
                dimClientes[c.IdCliente] = new DimCliente
                {
                    IdCliente = c.IdCliente,
                    NombreCliente = string.IsNullOrWhiteSpace(c.Nombre) ? "Cliente API" : c.Nombre,
                    Email = c.Email,
                    Pais = c.Pais,
                    Ciudad = c.Ciudad
                };
            }

            foreach (var c in dbData.Clientes)
            {
                dimClientes[c.IdCliente] = new DimCliente
                {
                    IdCliente = c.IdCliente,
                    NombreCliente = string.IsNullOrWhiteSpace(c.Nombre) ? $"Cliente DB {c.IdCliente}" : c.Nombre,
                    Email = c.Email,
                    Pais = string.IsNullOrWhiteSpace(c.Pais) ? "N/A" : c.Pais,
                    Ciudad = string.IsNullOrWhiteSpace(c.Ciudad) ? "N/A" : c.Ciudad
                };
            }

            foreach (var s in dbData.Sales)
            {
                if (!dimClientes.ContainsKey(s.CustomerId))
                {
                    dimClientes[s.CustomerId] = new DimCliente
                    {
                        IdCliente = s.CustomerId,
                        NombreCliente = $"Cliente Historico {s.CustomerId}",
                        Email = null,
                        Pais = "N/A",
                        Ciudad = "N/A"
                    };
                }
            }

            await _dwhRepository.SaveDimClienteAsync(dimClientes.Values);
            _logger.LogInformation("Dim_Cliente cargada ({Count} clientes consolidados)", dimClientes.Count);

            // 3. Consolidar y Cargar Dim_Producto (CSV + API + BD)
            var dimProductos = new Dictionary<int, DimProducto>();

            foreach (var p in csvData.Products)
            {
                dimProductos[p.ProductID] = new DimProducto
                {
                    IdProducto = p.ProductID,
                    NombreProducto = string.IsNullOrWhiteSpace(p.ProductName) ? "Producto Desconocido" : p.ProductName,
                    Categoria = p.Category ?? "General",
                    PrecioUnitarioActual = p.Price
                };
            }

            foreach (var p in apiData.Products)
            {
                dimProductos[p.IdProducto] = new DimProducto
                {
                    IdProducto = p.IdProducto,
                    NombreProducto = string.IsNullOrWhiteSpace(p.Nombre) ? "Producto API" : p.Nombre,
                    Categoria = string.IsNullOrWhiteSpace(p.Categoria) ? "General" : p.Categoria,
                    PrecioUnitarioActual = p.Precio
                };
            }

            foreach (var p in dbData.Productos)
            {
                string nombreCat = categoriasDict.TryGetValue(p.IdCategoria, out var catNombre) ? catNombre : "General";
                dimProductos[p.IdProducto] = new DimProducto
                {
                    IdProducto = p.IdProducto,
                    NombreProducto = string.IsNullOrWhiteSpace(p.Nombre) ? $"Producto DB {p.IdProducto}" : p.Nombre,
                    Categoria = nombreCat,
                    PrecioUnitarioActual = p.Precio
                };
            }

            foreach (var s in dbData.Sales)
            {
                if (!dimProductos.ContainsKey(s.ProductId))
                {
                    dimProductos[s.ProductId] = new DimProducto
                    {
                        IdProducto = s.ProductId,
                        NombreProducto = $"Producto Historico {s.ProductId}",
                        Categoria = "Historico",
                        PrecioUnitarioActual = s.Quantity > 0 ? s.TotalPrice / s.Quantity : s.TotalPrice
                    };
                }
            }

            await _dwhRepository.SaveDimProductoAsync(dimProductos.Values);
            _logger.LogInformation("Dim_Producto cargada ({Count} productos consolidados)", dimProductos.Count);

            // 4. Generar y Cargar Dim_Tiempo
            var fechas = csvData.Orders.Select(o => o.OrderDate.Date)
                .Concat(dbData.Sales.Select(s => s.SaleDate.Date))
                .Where(d => d != default)
                .Distinct()  
                .ToList();

            if (!fechas.Any())
            {
                fechas.Add(DateTime.Today);
            }

            var cultureEs = new CultureInfo("es-ES");
            var dimTiempos = fechas.Select(dt => new DimTiempo
            {
                IdTiempo = int.Parse(dt.ToString("yyyyMMdd")),
                Fecha = dt.Date,
                Anio = dt.Year,
                Mes = dt.Month,
                Dia = dt.Day,
                Trimestre = (dt.Month - 1) / 3 + 1,
                NombreMes = dt.ToString("MMMM", cultureEs),
                DiaSemana = dt.ToString("dddd", cultureEs)
            }).ToList();

            await _dwhRepository.SaveDimTiempoAsync(dimTiempos);
            _logger.LogInformation("Dim_Tiempo cargada ({Count} registros de fechas)", dimTiempos.Count);

            _logger.LogInformation("==================================================================");
            _logger.LogInformation(" CARGA DE DIMENSIONES AL DWH COMPLETADA CON ÉXITO");
            _logger.LogInformation("==================================================================");
        }
    }
}
