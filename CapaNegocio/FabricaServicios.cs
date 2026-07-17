using CapaDatos;
using CapaEntidad.Interfaces;
using Utilidades;

namespace CapaNegocio
{
    /// <summary>
    /// Fábrica estática que centraliza la creación de servicios del sistema.
    /// Implementa el patrón Singleton para repositorios y Logger,
    /// garantizando una única instancia de cada dependencia.
    /// </summary>
    public static class FabricaServicios
    {
        private static readonly ILog _log = new Logger();
        private static readonly ClienteRepositorio _repoCliente = new();
        private static readonly CuentaRepositorio _repoCuenta = new();
        private static readonly TransaccionRepositorio _repoTx = new();
        private static readonly CreditoRepositorio _repoCredito = new();
        private static readonly UsuarioRepositorio _repoUsuario = new();

        public static ILog ObtenerLog() => _log;
        public static ClienteServicio ObtenerClienteServicio() => new(_repoCliente, _repoUsuario, _log);
        public static CuentaServicio ObtenerCuentaServicio() =>
            new(_repoCuenta, _repoTx, _repoCliente, _log);
        public static CreditoServicio ObtenerCreditoServicio() =>
            new(_repoCredito, _repoCliente, _log);
        public static ReporteServicio ObtenerReporteServicio() =>
            new(_repoCliente, _repoCuenta, _repoTx, _repoCredito, _log);
    }
}
