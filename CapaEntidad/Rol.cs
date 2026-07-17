namespace CapaEntidad
{
    /// <summary>
    /// Enumera los roles disponibles en el sistema bancario.
    /// El primer usuario registrado obtiene Administrador; los siguientes son Cliente.
    /// </summary>
    public enum Rol
    {
        Administrador,
        Cajero,
        Cliente
    }
}
