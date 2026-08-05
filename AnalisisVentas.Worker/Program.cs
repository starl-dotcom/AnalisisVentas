using Microsoft.EntityFrameworkCore;
using AnalisisVentas.Data.Context;
using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Persistence.Repositories.Csv;
using AnalisisVentas.Data.Persistence.Repositories.Api;
using AnalisisVentas.Data.Persistence.Repositories.Db;
using AnalisisVentas.Worker.Extractors;
using AnalisisVentas.Worker.Loaders;
using AnalisisVentas.Worker;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var connectionString = context.Configuration.GetConnectionString("DbAnalisisContext");

        // Registrar EF Core DbContext
        services.AddDbContext<DbAnalisisContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        // Registrar Repositorios (Persistence)
        services.AddScoped<IFileReaderRepository, CsvFileReaderRepository>();
        services.AddHttpClient<IApiRepository, ApiRepository>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddScoped<IDbRepository, DbRepository>();

        // Registrar Extractores y Loaders (Worker)
        services.AddScoped<ICsvExtractor, CsvExtractor>();
        services.AddScoped<IApiExtractor, ApiExtractor>();
        services.AddScoped<IDatabaseExtractor, DatabaseExtractor>();
        services.AddScoped<DataLoader>();

        // Registrar Worker Service (.NET 8 BackgroundService)
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
