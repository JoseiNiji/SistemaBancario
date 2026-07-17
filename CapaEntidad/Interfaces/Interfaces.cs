namespace CapaEntidad.Interfaces
{
    /// <summary>
    /// Define el contrato para las transacciones bancarias.
    /// </summary>
    public interface ITransaccion
    {
        string Id { get; set; }
        string NumeroCuenta { get; set; }
        decimal Monto { get; set; }
        DateTime Fecha { get; set; }
        string ObtenerTipo();
    }

    /// <summary>
    /// Define el contrato para la generación de reportes en formatos CSV y TXT.
    /// </summary>
    public interface IReporte
    {
        string GenerarContenidoCsv();
        string GenerarContenidoTxt();
        string ObtenerNombreReporte();
    }

    /// <summary>
    /// Define el contrato para el registro de logs del sistema.
    /// </summary>
    public interface ILog
    {
        Task RegistrarErrorAsync(Exception ex);
        Task RegistrarInfoAsync(string mensaje);
        Task RegistrarOperacionAsync(string operacion, string usuario, string detalle);
    }
}
