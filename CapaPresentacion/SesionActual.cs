using CapaEntidad;

namespace CapaPresentacion
{
    /// <summary>
    /// Mantiene el estado de la sesión actual del usuario logueado.
    /// Proporciona acceso global al cliente autenticado y verifica si es administrador.
    /// </summary>
    public static class SesionActual
    {
        public static Cliente? ClienteLogueado { get; private set; }

        /// <summary>
        /// Indica si el usuario logueado tiene rol de Administrador.
        /// </summary>
        public static bool EsAdministrador => ClienteLogueado?.Rol == Rol.Administrador;

        /// <summary>
        /// Inicia sesión almacenando el cliente autenticado.
        /// </summary>
        public static void IniciarSesion(Cliente cliente) => ClienteLogueado = cliente;

        /// <summary>
        /// Cierra la sesión actual limpiando los datos del cliente.
        /// </summary>
        public static void CerrarSesion() => ClienteLogueado = null;
    }
}
