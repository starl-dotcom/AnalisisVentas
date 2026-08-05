namespace AnalisisVentas.Data.Entities.Db
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdVenta_Origen { get; set; }
        public int IdCliente { get; set; }
        public int IdFuente { get; set; }
        public DateTime Fecha { get; set; }
        public string? Estado { get; set; }
    }
}
