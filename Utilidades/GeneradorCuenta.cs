namespace Utilidades
{
    /// <summary>
    /// Genera números de cuenta bancaria únicos para el sistema.
    /// Formato: prefijo (22) + fecha (yyyyMMdd) + 4 dígitos aleatorios.
    /// </summary>
    public static class GeneradorCuenta
    {
        private static readonly Random _rnd = new();

        public static string GenerarNumeroCuenta(string prefijo = "22")
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd");
            string aleatorio = _rnd.Next(1000, 9999).ToString();
            return $"{prefijo}{timestamp}{aleatorio}";
        }
    }
}
