namespace AnalisisVentas.Data.Interfaces
{
    public interface IFileReaderRepository
    {
        Task<IEnumerable<T>> ReadFileAsync<T>(string filePath) where T : class;
    }
}
