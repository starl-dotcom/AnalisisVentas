namespace AnalisisVentas.Data.Entities.Dwh.Dimensions
{
    public class DimTiempo
    {
        public int IdTiempo { get; set; }
        public DateTime Fecha { get; set; }
        public int Anio { get; set; }
        public int Mes { get; set; }
        public int Dia { get; set; }
        public int Trimestre { get; set; }
        public string NombreMes { get; set; } = string.Empty;
        public string DiaSemana { get; set; } = string.Empty;
    }
}
