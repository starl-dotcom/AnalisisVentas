namespace AnalisisVentas.Data.DTOs
{
    // Configuración tipada para la lectura de archivos CSV

    public class CsvSettings
    {
        public string BasePath { get; set; } = "Data/csv";
    }

    // Configuración tipada para el consumo de la API REST externa

    public class ApiSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
    }
}
