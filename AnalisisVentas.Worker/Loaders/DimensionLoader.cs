using System.Globalization;
using AnalisisVentas.Data.Common;
using AnalisisVentas.Data.DTOs;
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
            CsvExtractionResult csvData,
            ApiExtractionResult apiData,
            DbExtractionResult dbData)
        {
            _logger.LogInformation("--- Iniciando Carga de Dimensiones al Data Warehouse (AnalisisVentasDWH) ---");

            var categoriasDict = SafeGetCategoriasDict(dbData.Categorias);

            // 1. Cargar Dim_Fuente 
            await SafeLoadDimensionAsync(async () =>
            {
                var fuentes = new List<DimFuente>
                {
                    new DimFuente { IdFuente = (int)FuenteDatosEnum.Csv, NombreFuente = "Archivos CSV" },
                    new DimFuente { IdFuente = (int)FuenteDatosEnum.Api, NombreFuente = "API REST Externa" },
                    new DimFuente { IdFuente = (int)FuenteDatosEnum.BaseDeDatos, NombreFuente = "Base de Datos Relacional" }
                };
                await _dwhRepository.SaveDimFuenteAsync(fuentes);
            }, "Dim_Fuente");

            // 2. Consolidar y Cargar Dim_Cliente
            await SafeLoadDimensionAsync(async () =>
            {
                var clientes = BuildClientes(csvData.Customers, apiData.Customers, dbData.Clientes, dbData.Sales);
                await _dwhRepository.SaveDimClienteAsync(clientes);
            }, "Dim_Cliente");

            // 3. Consolidar y Cargar Dim_Producto
            await SafeLoadDimensionAsync(async () =>
            {
                var productos = BuildProductos(csvData.Products, apiData.Products, dbData.Productos, dbData.Sales, categoriasDict);
                await _dwhRepository.SaveDimProductoAsync(productos);
            }, "Dim_Producto");

            // 4. Generar y Cargar Dim_Tiempo
            await SafeLoadDimensionAsync(async () =>
            {
                var tiempos = BuildTiempos(csvData.Orders, dbData.Sales);
                await _dwhRepository.SaveDimTiempoAsync(tiempos);
            }, "Dim_Tiempo");

            _logger.LogInformation("==================================================================");
            _logger.LogInformation(" CARGA DE DIMENSIONES AL DWH COMPLETADA");
            _logger.LogInformation("==================================================================");
        }

        private async Task SafeLoadDimensionAsync(Func<Task> loadAction, string dimensionName)
        {
            try
            {
                await loadAction();
                _logger.LogInformation("{Dimension} cargada exitosamente", dimensionName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar {Dimension} en el DWH", dimensionName);
            }
        }

        private Dictionary<int, string> SafeGetCategoriasDict(IEnumerable<Categoria> categorias)
        {
            try
            {
                return categorias.ToDictionary(c => c.IdCategoria, c => c.Nombre);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudieron mapear las categorías de la BD. Se usará categoría predeterminada.");
                return new Dictionary<int, string>();
            }
        }

        private static IEnumerable<DimCliente> BuildClientes(
            IEnumerable<Customer> csvCustomers,
            IEnumerable<ApiCustomer> apiCustomers,
            IEnumerable<Cliente> dbClientes,
            IEnumerable<HistoricalSale> sales)
        {
            var dimClientes = new Dictionary<int, DimCliente>();

            foreach (var c in csvCustomers)
            {
                string fullName = $"{c.FirstName} {c.LastName}".Trim();
                dimClientes[c.CustomerID] = new DimCliente
                {
                    IdCliente     = c.CustomerID,
                    NombreCliente = string.IsNullOrWhiteSpace(fullName) ? "Cliente Desconocido" : fullName,
                    Email         = c.Email,
                    Pais          = c.Country,
                    Ciudad        = c.City
                };
            }

            foreach (var c in apiCustomers)
            {
                dimClientes[c.IdCliente] = new DimCliente
                {
                    IdCliente     = c.IdCliente,
                    NombreCliente = string.IsNullOrWhiteSpace(c.Nombre) ? "Cliente API" : c.Nombre,
                    Email         = c.Email,
                    Pais          = c.Pais,
                    Ciudad        = c.Ciudad
                };
            }

            foreach (var c in dbClientes)
            {
                dimClientes[c.IdCliente] = new DimCliente
                {
                    IdCliente     = c.IdCliente,
                    NombreCliente = string.IsNullOrWhiteSpace(c.Nombre) ? $"Cliente DB {c.IdCliente}" : c.Nombre,
                    Email         = c.Email,
                    Pais          = string.IsNullOrWhiteSpace(c.Pais)   ? "N/A" : c.Pais,
                    Ciudad        = string.IsNullOrWhiteSpace(c.Ciudad) ? "N/A" : c.Ciudad
                };
            }

            foreach (var s in sales)
            {
                if (!dimClientes.ContainsKey(s.CustomerId))
                {
                    dimClientes[s.CustomerId] = new DimCliente
                    {
                        IdCliente     = s.CustomerId,
                        NombreCliente = $"Cliente Historico {s.CustomerId}",
                        Email         = null,
                        Pais          = "N/A",
                        Ciudad        = "N/A"
                    };
                }
            }

            return dimClientes.Values;
        }

        private static IEnumerable<DimProducto> BuildProductos(
            IEnumerable<Product> csvProducts,
            IEnumerable<ApiProduct> apiProducts,
            IEnumerable<Producto> dbProductos,
            IEnumerable<HistoricalSale> sales,
            Dictionary<int, string> categoriasDict)
        {
            var dimProductos = new Dictionary<int, DimProducto>();

            foreach (var p in csvProducts)
            {
                dimProductos[p.ProductID] = new DimProducto
                {
                    IdProducto           = p.ProductID,
                    NombreProducto       = string.IsNullOrWhiteSpace(p.ProductName) ? "Producto Desconocido" : p.ProductName,
                    Categoria            = p.Category ?? "General",
                    PrecioUnitarioActual = p.Price
                };
            }

            foreach (var p in apiProducts)
            {
                dimProductos[p.IdProducto] = new DimProducto
                {
                    IdProducto           = p.IdProducto,
                    NombreProducto       = string.IsNullOrWhiteSpace(p.Nombre) ? "Producto API" : p.Nombre,
                    Categoria            = string.IsNullOrWhiteSpace(p.Categoria) ? "General" : p.Categoria,
                    PrecioUnitarioActual = p.Precio
                };
            }

            foreach (var p in dbProductos)
            {
                string nombreCat = categoriasDict.TryGetValue(p.IdCategoria, out var catNombre) ? catNombre : "General";
                dimProductos[p.IdProducto] = new DimProducto
                {
                    IdProducto           = p.IdProducto,
                    NombreProducto       = string.IsNullOrWhiteSpace(p.Nombre) ? $"Producto DB {p.IdProducto}" : p.Nombre,
                    Categoria            = nombreCat,
                    PrecioUnitarioActual = p.Precio
                };
            }

            foreach (var s in sales)
            {
                if (!dimProductos.ContainsKey(s.ProductId))
                {
                    dimProductos[s.ProductId] = new DimProducto
                    {
                        IdProducto           = s.ProductId,
                        NombreProducto       = $"Producto Historico {s.ProductId}",
                        Categoria            = "Historico",
                        PrecioUnitarioActual = DwhExtensions.CalculateUnitPrice(s.Quantity, s.TotalPrice)
                    };
                }
            }

            return dimProductos.Values;
        }

        private static IEnumerable<DimTiempo> BuildTiempos(IEnumerable<Order> orders, IEnumerable<HistoricalSale> sales)
        {
            var fechas = orders.Select(o => o.OrderDate.Date)
                .Concat(sales.Select(s => s.SaleDate.Date))
                .Where(d => d != default)
                .Distinct()
                .ToList();

            if (!fechas.Any())
            {
                fechas.Add(DateTime.Today);
            }

            var cultureEs = new CultureInfo("es-ES");
            return fechas.Select(dt => new DimTiempo
            {
                IdTiempo  = dt.ToIdTiempo(),
                Fecha     = dt.Date,
                Anio      = dt.Year,
                Mes       = dt.Month,
                Dia       = dt.Day,
                Trimestre = (dt.Month - 1) / 3 + 1,
                NombreMes = dt.ToString("MMMM", cultureEs),
                DiaSemana = dt.ToString("dddd", cultureEs)
            }).ToList();
        }
    }
}

