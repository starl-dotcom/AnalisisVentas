namespace AnalisisVentas.Data.Entities.Dwh.Dimensions
{
    public class DimProducto
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecioUnitarioActual { get; set; }
    }
}
