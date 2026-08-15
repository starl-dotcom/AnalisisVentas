using Microsoft.EntityFrameworkCore;
using AnalisisVentas.Data.Context;
using AnalisisVentas.Data.Interfaces;
using AnalisisVentas.Data.Persistence.Repositories.Csv;
using AnalisisVentas.Data.Persistence.Repositories.Api;
using AnalisisVentas.Data.Persistence.Repositories.Db;
using AnalisisVentas.Worker.Extractors;
using AnalisisVentas.Worker.Loaders;
using AnalisisVentas.Worker;

using AnalisisVentas.Data.DTOs;
using AnalisisVentas.Data.Persistence.Repositories.Dwh;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // Registrar Opciones Tipadas 
        services.Configure<CsvSettings>(context.Configuration.GetSection("CsvSettings"));
        services.Configure<ApiSettings>(context.Configuration.GetSection("ApiSettings"));

        var connectionString = context.Configuration.GetConnectionString("DbAnalisisContext");
        var dwhConnectionString = context.Configuration.GetConnectionString("DbDwhContext");

        // Registrar EF Core DbContexts
        services.AddDbContext<DbAnalisisContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddDbContext<DbDwhContext>(options =>
        {
            options.UseSqlServer(dwhConnectionString);
        });

        // Registrar Repositorios (Persistence)
        services.AddScoped<IFileReaderRepository, CsvFileReaderRepository>();
        services.AddHttpClient<IApiRepository, ApiRepository>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddScoped<IDbRepository, DbRepository>();
        services.AddScoped<IDwhRepository, DwhRepository>();

        // Registrar Extractores y Loaders (Worker)
        services.AddScoped<ICsvExtractor, CsvExtractor>();
        services.AddScoped<IApiExtractor, ApiExtractor>();
        services.AddScoped<IDatabaseExtractor, DatabaseExtractor>();
        services.AddScoped<DataLoader>();
        services.AddScoped<DimensionLoader>();
        services.AddScoped<FactLoader>();

        // Registrar Worker Service (.NET 8 BackgroundService)
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
