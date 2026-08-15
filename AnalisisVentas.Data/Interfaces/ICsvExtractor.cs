using AnalisisVentas.Data.DTOs;

namespace AnalisisVentas.Data.Interfaces
{
    public interface ICsvExtractor : IExtractor<CsvExtractionResult>
    {
        Task<IEnumerable<T>> ExtractFileAsync<T>(string fileName) where T : class;
        Task<IEnumerable<T>> ReadFileAsync<T>(string filePath) where T : class;
    }
}
