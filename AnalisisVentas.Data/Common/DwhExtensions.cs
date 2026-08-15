namespace AnalisisVentas.Data.Common
{
    public static class DwhExtensions
    {
        // Convierte una fecha DateTime a su clave numérica de dimensión tiempo (YYYYMMDD)
        public static int ToIdTiempo(this DateTime date)
            => int.Parse(date.ToString("yyyyMMdd"));

        // Calcula el precio unitario de forma segura evitando división por cero
        public static decimal CalculateUnitPrice(int quantity, decimal totalPrice)
            => quantity > 0 ? totalPrice / quantity : 0;
    }
}
