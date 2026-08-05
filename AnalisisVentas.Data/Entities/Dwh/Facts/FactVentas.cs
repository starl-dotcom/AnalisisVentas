namespace AnalisisVentas.Data.Entities.Dwh.Facts
{
    public class FactVentas
    {
        public int IdFactVenta { get; set; }
        public int IdVenta_Origen { get; set; }
        public int IdTiempo { get; set; }
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public int IdFuente { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal TotalVenta { get; set; }
    }
}
