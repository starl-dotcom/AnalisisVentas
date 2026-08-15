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
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var csvExtractor      = scope.ServiceProvider.GetRequiredService<ICsvExtractor>();
                        var apiExtractor      = scope.ServiceProvider.GetRequiredService<IApiExtractor>();
                        var databaseExtractor = scope.ServiceProvider.GetRequiredService<IDatabaseExtractor>();
                        var dwhRepository     = scope.ServiceProvider.GetRequiredService<IDwhRepository>();
                        var dataLoader        = scope.ServiceProvider.GetRequiredService<DataLoader>();
                        var dimensionLoader   = scope.ServiceProvider.GetRequiredService<DimensionLoader>();
                        var factLoader        = scope.ServiceProvider.GetRequiredService<FactLoader>();

                        // ── FASE 1: EXTRACCIÓN ──
                        var csvTask = csvExtractor.ExtractAllAsync();
                        var apiTask = apiExtractor.ExtractAllAsync();
                        var dbTask  = databaseExtractor.ExtractAllAsync();

                        await Task.WhenAll(csvTask, apiTask, dbTask);

                        var csvResult = await csvTask;
                        var apiResult = await apiTask;
                        var dbResult  = await dbTask;

                        // Reportar estado de cada fuente 
                        ReportExtractionStatus("CSV", csvResult.IsSuccess, csvResult.ErrorMessage);
                        ReportExtractionStatus("API REST", apiResult.IsSuccess, apiResult.ErrorMessage);
                        ReportExtractionStatus("BD Relacional", dbResult.IsSuccess, dbResult.ErrorMessage);

                        // ── FASE 2: STAGING ──
                        await dataLoader.SaveStagingFilesAsync(csvResult, apiResult, dbResult);

                        // ── FASE 3: CARGA AL DWH ──
                        using (var transaction = await dwhRepository.BeginTransactionAsync())
                        {
                            try
                            {
                                await dwhRepository.ClearDataWarehouseAsync();
                                await dimensionLoader.LoadDimensionsAsync(csvResult, apiResult, dbResult);
                                await factLoader.LoadFactsAsync(csvResult, apiResult, dbResult);

                                await transaction.CommitAsync(stoppingToken);
                                _logger.LogInformation("Transacción del DWH confirmada (COMMIT). Carga atómica completada.");
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error durante la carga al DWH. Ejecutando ROLLBACK...");
                                await transaction.RollbackAsync(stoppingToken);
                                _logger.LogWarning("ROLLBACK completado. El DWH mantiene su estado anterior intacto.");
                                throw; 
                            }
                        }

                        stopwatch.Stop();
                        _logger.LogInformation("==================================================================");
                        _logger.LogInformation(" PROCESO DE EXTRACCIÓN Y CARGA COMPLETADO");
                        _logger.LogInformation(" Tiempo Total: {ElapsedMs} ms", stopwatch.ElapsedMilliseconds);
                        _logger.LogInformation(" Estado de Fuentes:");
                        _logger.LogInformation("   CSV:           {Status}", csvResult.IsSuccess ? "OK" : "FALLÓ");
                        _logger.LogInformation("   API REST:      {Status}", apiResult.IsSuccess ? "OK" : "FALLÓ");
                        _logger.LogInformation("   BD Relacional: {Status}", dbResult.IsSuccess ? "OK" : "FALLÓ");
                        _logger.LogInformation(" Registros Extraídos:");
                        _logger.LogInformation("   CSV: {Customers} clientes, {Products} productos, {Orders} órdenes", 
                            csvResult.Customers.Count(), csvResult.Products.Count(), csvResult.Orders.Count());
                        _logger.LogInformation("   API REST: {Products} productos, {Customers} clientes", 
                            apiResult.Products.Count(), apiResult.Customers.Count());
                        _logger.LogInformation("   BD Relacional: {Sales} ventas, {Clientes} clientes, {Productos} productos", 
                            dbResult.Sales.Count(), dbResult.Clientes.Count(), dbResult.Productos.Count());
                        _logger.LogInformation("==================================================================");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ocurrió un error crítico durante el proceso de extracción ETL");
                }

                _logger.LogInformation("Próxima ejecución del ciclo ETL en 60 segundos...");
                await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
            }
        }

        // Reporta el estado de una fuente de extracción, distinguiendo "sin datos" de "fallo real".
        private void ReportExtractionStatus(string sourceName, bool isSuccess, string? errorMessage)
        {
            if (isSuccess)
            {
                _logger.LogInformation("Fuente {Source}: Extracción exitosa.", sourceName);
            }
            else
            {
                _logger.LogWarning("Fuente {Source}: FALLÓ la extracción. Error: {Error}. " +
                    "Los datos de esta fuente se omitirán en la carga.", sourceName, errorMessage ?? "Desconocido");
            }
        }
    }
}
