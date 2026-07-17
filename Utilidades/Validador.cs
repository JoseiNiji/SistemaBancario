using System.Text.RegularExpressions;
using CapaEntidad.Excepciones;

namespace Utilidades
{
    /// <summary>
    /// Utilidad de validación para cédulas, correos electrónicos y contraseñas.
    /// Proporciona métodos estáticos de validación y generación de hash SHA256.
    /// </summary>
    public static class Validador
    {
        private static readonly Regex RegexCorreo =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex RegexDigitos =
            new(@"^\d{10}$", RegexOptions.Compiled);

        private static readonly HashSet<string> PatronesRechazados =
        [
            "0000000000", "1111111111", "2222222222", "3333333333",
            "4444444444", "5555555555", "6666666666", "7777777777",
            "8888888888", "9999999999",
        ];

        /// <summary>
        /// Valida que la cédula tenga 10 dígitos y no sea un patrón repetitivo.
        /// </summary>
        public static void ValidarCedula(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !RegexDigitos.IsMatch(id))
                throw new IdentificacionInvalidaException(id);

            if (PatronesRechazados.Contains(id))
                throw new IdentificacionInvalidaException(id);
        }

        /// <summary>
        /// Verifica si una cédula es válida sin lanzar excepciones.
        /// </summary>
        public static bool EsCedulaValida(string id)
        {
            try { ValidarCedula(id); return true; }
            catch { return false; }
        }

        /// <summary>
        /// Valida el formato básico de un correo electrónico.
        /// </summary>
        public static void ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo) || !RegexCorreo.IsMatch(correo))
                throw new CorreoInvalidoException(correo);
        }

        /// <summary>
        /// Verifica si un correo tiene formato válido sin lanzar excepciones.
        /// </summary>
        public static bool EsCorreoValido(string correo) =>
            !string.IsNullOrWhiteSpace(correo) && RegexCorreo.IsMatch(correo);

        /// <summary>
        /// Genera el hash SHA256 de una contraseña en formato hexadecimal.
        /// </summary>
        public static string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
