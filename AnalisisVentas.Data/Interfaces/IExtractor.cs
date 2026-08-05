namespace AnalisisVentas.Data.Interfaces
{
    public interface IExtractor<TResult>
    {
        Task<TResult> ExtractAllAsync();
    }
}
