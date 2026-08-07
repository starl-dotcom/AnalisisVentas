using System.Diagnostics;
using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Worker.Loaders;

namespace AnalisisVentas.Worker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("==================================================================");
            _logger.LogInformation(" Inicio del Servicio de Extracción ETL (.NET 8 Worker Service)");
            _logger.LogInformation("==================================================================");

            while (!stoppingToken.IsCancellationRequested)
            {
                var stopwatch = Stopwatch.StartNew();
                _logger.LogInformation("Iniciando extracción asíncrona y paralela desde múltiples fuentes...");

                try
                {
                    // Crear un Scope para resolver DbContext y Extractores de forma limpia 
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var csvExtractor = scope.ServiceProvider.GetRequiredService<ICsvExtractor>();
                        var apiExtractor = scope.ServiceProvider.GetRequiredService<IApiExtractor>();
                        var databaseExtractor = scope.ServiceProvider.GetRequiredService<IDatabaseExtractor>();
                        var dataLoader = scope.ServiceProvider.GetRequiredService<DataLoader>();
                        var dimensionLoader = scope.ServiceProvider.GetRequiredService<DimensionLoader>();

                        // 1. Iniciar tareas de extracción simultáneamente (Paralelismo y Rendimiento)
                        var csvTask = csvExtractor.ExtractAllAsync();
                        var apiTask = apiExtractor.ExtractAllAsync();
                        var dbTask  = databaseExtractor.ExtractAllAsync();

                        // 2. Esperar a que las 3 fuentes completen
                        await Task.WhenAll(csvTask, apiTask, dbTask);

                        var csvResult = await csvTask;
                        var apiResult = await apiTask;
                        var dbResult  = await dbTask;

                        // 3. Cargar en Staging
                        await dataLoader.SaveStagingFilesAsync(csvResult, apiResult, dbResult);

                        // 4. Cargar Dimensiones en AnalisisVentasDWH
                        await dimensionLoader.LoadDimensionsAsync(csvResult, apiResult, dbResult);

                        stopwatch.Stop();
                        _logger.LogInformation("==================================================================");
                        _logger.LogInformation(" PROCESO DE EXTRACCIÓN Y CARGA COMPLETADO CON ÉXITO");
                        _logger.LogInformation(" Tiempo Total: {ElapsedMs} ms", stopwatch.ElapsedMilliseconds);
                        _logger.LogInformation(" Resumen de Registros Extraídos:");
                        _logger.LogInformation(" CSV: {Customers} clientes, {Products} productos, {Orders} órdenes", 
                            csvResult.Customers.Count(), csvResult.Products.Count(), csvResult.Orders.Count());
                        _logger.LogInformation(" API REST: {Products} productos, {Customers} clientes", 
                            apiResult.Products.Count(), apiResult.Customers.Count());
                        _logger.LogInformation(" BD Relacional: {Sales} ventas, {Clientes} clientes, {Productos} productos", 
                            dbResult.Sales.Count(), dbResult.Clientes.Count(), dbResult.Productos.Count());
                        _logger.LogInformation("==================================================================");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, " Ocurrió un error crítico durante el proceso de extracción ETL");
                }

                _logger.LogInformation("Próxima ejecución del ciclo ETL en 60 segundos...");
                await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
            }
        }
    }
}
