namespace CapaEntidad
{
    /// <summary>
    /// Representa un cliente del sistema bancario.
    /// Contiene datos personales, fecha de registro y rol asignado.
    /// </summary>
    public class Cliente
    {
        public string Identificacion  { get; set; } = string.Empty;
        public string Nombre          { get; set; } = string.Empty;
        public string Apellido        { get; set; } = string.Empty;
        public string Correo          { get; set; } = string.Empty;
        public string Telefono        { get; set; } = string.Empty;
        public string Direccion       { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public Rol Rol                { get; set; } = Rol.Cliente;

        /// <summary>
        /// Nombre completo computado (Nombre + Apellido).
        /// </summary>
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
