using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using AnalisisVentas.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace AnalisisVentas.Data.Persistence.Repositories.Csv
{
    public class CsvFileReaderRepository : IFileReaderRepository
    {
        private readonly ILogger<CsvFileReaderRepository> _logger;

        public CsvFileReaderRepository(ILogger<CsvFileReaderRepository> logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<T>> ReadFileAsync<T>(string filePath) where T : class
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Archivo CSV no encontrado: {filePath}", filePath);

            int badDataCount = 0;
            int missingFieldCount = 0;

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,

                // Registrar cada campo faltante en vez de ignorarlo silenciosamente
                MissingFieldFound = args =>
                {
                    missingFieldCount++;
                    _logger.LogWarning(
                        "CSV [{File}] — Campo faltante: '{FieldName}' en índice {Index}",
                        Path.GetFileName(filePath), args.HeaderNames?.FirstOrDefault() ?? "?", args.Index);
                },

                // Validar headers pero loguear en vez de lanzar excepción
                HeaderValidated = args =>
                {
                    if (args.InvalidHeaders.Any())
                    {
                        foreach (var invalid in args.InvalidHeaders)
                        {
                            _logger.LogWarning(
                                "CSV [{File}] — Header esperado no encontrado: '{HeaderName}'",
                                Path.GetFileName(filePath), invalid.Names?.FirstOrDefault() ?? "?");
                        }
                    }
                },

                // Registrar cada fila con datos corruptos en vez de ignorarla
                BadDataFound = args =>
                {
                    badDataCount++;
                    _logger.LogWarning(
                        "CSV [{File}] — Fila con datos corruptos descartada. Contenido crudo: '{RawRecord}'",
                        Path.GetFileName(filePath), args.RawRecord?.Trim());
                }
            };

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);
            var records = new List<T>();
            await foreach (var record in csv.GetRecordsAsync<T>())
                records.Add(record);

            // Resumen de calidad de datos al final de cada archivo
            if (badDataCount > 0 || missingFieldCount > 0)
            {
                _logger.LogWarning(
                    "CSV [{File}] — Resumen de calidad: {BadData} filas con datos corruptos, {MissingFields} campos faltantes detectados",
                    Path.GetFileName(filePath), badDataCount, missingFieldCount);
            }

            return records;
        }
    }
}
