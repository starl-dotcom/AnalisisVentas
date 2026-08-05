namespace AnalisisVentas.Data.Entities.Dwh.Dimensions
{
    public class DimCliente
    {
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Pais { get; set; }
        public string? Ciudad { get; set; }
    }
}
