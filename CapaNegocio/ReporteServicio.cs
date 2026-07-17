using CapaDatos;
using CapaEntidad;
using CapaEntidad.Interfaces;
using System.Text;

namespace CapaNegocio
{
    /// <summary>
    /// Servicio de negocio para la generación de reportes financieros.
    /// Proporciona consultas de cuentas con mayor saldo, clientes con más movimientos
    /// y créditos pendientes, con exportación a CSV y TXT.
    /// </summary>
    public class ReporteServicio
    {
        private readonly ClienteRepositorio _repoCliente;
        private readonly CuentaRepositorio _repoCuenta;
        private readonly TransaccionRepositorio _repoTx;
        private readonly CreditoRepositorio _repoCredito;
        private readonly ILog _log;

        public ReporteServicio(ClienteRepositorio repoCliente,
                               CuentaRepositorio repoCuenta,
                               TransaccionRepositorio repoTx,
                               CreditoRepositorio repoCredito,
                               ILog log)
        {
            _repoCliente = repoCliente;
            _repoCuenta = repoCuenta;
            _repoTx = repoTx;
            _repoCredito = repoCredito;
            _log = log;
        }

        /// <summary>
        /// Obtiene las cuentas con mayor saldo, incluyendo el nombre del cliente.
        /// </summary>
        public async Task<List<(string NumeroCuenta, string Cliente, decimal Saldo)>>
            CuentasConMayorSaldoAsync(int top = 10)
        {
            var cuentas = await _repoCuenta.ObtenerTodasAsync();
            var clientes = await _repoCliente.ObtenerTodosAsync();

            return cuentas
                .OrderByDescending(c => c.Saldo)
                .Take(top)
                .Select(c =>
                {
                    var cli = clientes.FirstOrDefault(cl => cl.Identificacion == c.IdentificacionCliente);
                    return (c.NumeroCuenta, cli?.NombreCompleto ?? "Desconocido", c.Saldo);
                })
                .ToList();
        }

        /// <summary>
        /// Obtiene los clientes con mayor cantidad de movimientos en sus cuentas.
        /// </summary>
        public async Task<List<(string Cliente, int Movimientos)>> ClientesConMasMovimientosAsync(int top = 10)
        {
            var transacciones = await _repoTx.ObtenerTodasAsync();
            var clientes = await _repoCliente.ObtenerTodosAsync();
            var cuentas = await _repoCuenta.ObtenerTodasAsync();

            return clientes
                .Select(cl =>
                {
                    var numeros = cuentas
                        .Where(c => c.IdentificacionCliente == cl.Identificacion)
                        .Select(c => c.NumeroCuenta)
                        .ToHashSet();
                    int movs = transacciones.Count(t => numeros.Contains(t.NumeroCuenta));
                    return (cl.NombreCompleto, movs);
                })
                .OrderByDescending(x => x.movs)
                .Take(top)
                .ToList();
        }

        /// <summary>
        /// Obtiene los créditos pendientes de aprobación con datos del cliente.
        /// </summary>
        public async Task<List<(string Id, string Cliente, decimal Monto, string Tipo)>>
            CreditosPendientesAsync()
        {
            var creditos = await _repoCredito.ObtenerTodosAsync();
            var pendientes = creditos.Where(c => c.Estado == EstadoCredito.Pendiente);
            var clientes = await _repoCliente.ObtenerTodosAsync();

            return pendientes.Select(c =>
            {
                var cli = clientes.FirstOrDefault(cl => cl.Identificacion == c.IdentificacionCliente);
                return (c.Id, cli?.NombreCompleto ?? "Desconocido", c.MontoSolicitado, c.ObtenerTipo());
            }).ToList();
        }

        /// <summary>
        /// Genera contenido CSV del reporte de cuentas con mayor saldo.
        /// </summary>
        public async Task<string> GenerarCsvCuentasSaldoAsync()
        {
            var datos = await CuentasConMayorSaldoAsync(50);
            var sb = new StringBuilder();
            sb.AppendLine("NumeroCuenta,Cliente,Saldo");
            foreach (var (num, cli, saldo) in datos)
                sb.AppendLine($"{num},{cli},{saldo:F2}");
            return sb.ToString();
        }

        /// <summary>
        /// Genera contenido TXT formateado del reporte de cuentas con mayor saldo.
        /// </summary>
        public async Task<string> GenerarTxtCuentasSaldoAsync()
        {
            var datos = await CuentasConMayorSaldoAsync(50);
            var sb = new StringBuilder();
            sb.AppendLine("=== REPORTE: CUENTAS CON MAYOR SALDO ===");
            sb.AppendLine($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine(new string('-', 60));
            foreach (var (num, cli, saldo) in datos)
                sb.AppendLine($"  Cuenta: {num} | Cliente: {cli} | Saldo: {saldo:C2}");
            return sb.ToString();
        }

        /// <summary>
        /// Genera contenido CSV del reporte de clientes con más movimientos.
        /// </summary>
        public async Task<string> GenerarCsvMovimientosAsync()
        {
            var datos = await ClientesConMasMovimientosAsync(50);
            var sb = new StringBuilder();
            sb.AppendLine("Cliente,Movimientos");
            foreach (var (cli, movs) in datos)
                sb.AppendLine($"{cli},{movs}");
            return sb.ToString();
        }

        /// <summary>
        /// Genera contenido TXT formateado del reporte de clientes con más movimientos.
        /// </summary>
        public async Task<string> GenerarTxtMovimientosAsync()
        {
            var datos = await ClientesConMasMovimientosAsync(50);
            var sb = new StringBuilder();
            sb.AppendLine("=== REPORTE: CLIENTES CON MAS MOVIMIENTOS ===");
            sb.AppendLine($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine(new string('-', 60));
            foreach (var (cli, movs) in datos)
                sb.AppendLine($"  {cli}: {movs} movimiento(s)");
            return sb.ToString();
        }

        /// <summary>
        /// Exporta contenido a un archivo CSV en la carpeta Reportes/.
        /// </summary>
        public async Task ExportarCsvAsync(string contenido, string nombreArchivo)
        {
            string ruta = ObtenerRutaExportacion(nombreArchivo + ".csv");
            await File.WriteAllTextAsync(ruta, contenido, Encoding.UTF8);
            await _log.RegistrarOperacionAsync("ExportarCSV", "Sistema", $"Archivo={ruta}");
        }

        /// <summary>
        /// Exporta contenido a un archivo TXT en la carpeta Reportes/.
        /// </summary>
        public async Task ExportarTxtAsync(string contenido, string nombreArchivo)
        {
            string ruta = ObtenerRutaExportacion(nombreArchivo + ".txt");
            await File.WriteAllTextAsync(ruta, contenido, Encoding.UTF8);
            await _log.RegistrarOperacionAsync("ExportarTXT", "Sistema", $"Archivo={ruta}");
        }

        /// <summary>
        /// Obtiene la ruta completa para exportar archivos a la carpeta Reportes/.
        /// </summary>
        private static string ObtenerRutaExportacion(string nombreArchivo)
        {
            string dir = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Reportes"));
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, nombreArchivo);
        }
    }
}
