namespace AnalisisVentas.Data.Entities.Api
{
    public class ApiProduct
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Existencias { get; set; }
    }
}
