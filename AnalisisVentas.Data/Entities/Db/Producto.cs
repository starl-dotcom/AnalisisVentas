namespace AnalisisVentas.Data.Entities.Db
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public decimal Precio { get; set; }
        public int Existencias { get; set; }
    }
}
