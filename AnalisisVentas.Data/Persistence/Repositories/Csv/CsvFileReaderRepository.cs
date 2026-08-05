using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using AnalisisVentas.Data.Interfaces;

namespace AnalisisVentas.Data.Persistence.Repositories.Csv
{
    public class CsvFileReaderRepository : IFileReaderRepository
    {
        public async Task<IEnumerable<T>> ReadFileAsync<T>(string filePath) where T : class
        {
            if (!File.Exists(filePath))
                return Enumerable.Empty<T>();

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null,
                BadDataFound = null
            };

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);
            var records = new List<T>();
            await foreach (var record in csv.GetRecordsAsync<T>())
                records.Add(record);

            return records;
        }
    }
}
