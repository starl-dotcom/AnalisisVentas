namespace AnalisisVentas.Data.Entities.Db
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Pais { get; set; }
        public string? Telefono { get; set; }
        public string? Ciudad { get; set; }
    }
}
