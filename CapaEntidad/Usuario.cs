namespace CapaEntidad
{
    /// <summary>
    /// Representa las credenciales de acceso de un usuario al sistema.
    /// La contraseña se almacena como hash SHA256.
    /// </summary>
    public class Usuario
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Identificacion { get; set; } = string.Empty;
        public Rol Rol { get; set; } = Rol.Cliente;
    }
}
