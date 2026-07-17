using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de reportes financieros para administradores.
    /// Permite generar tres tipos de reportes: cuentas con mayor saldo,
    /// clientes con más movimientos y créditos pendientes.
    /// Los reportes pueden exportarse a CSV o TXT.
    /// </summary>
    public partial class FormReportes : Form
    {
        private readonly ReporteServicio _svc = FabricaServicios.ObtenerReporteServicio();

        public FormReportes() => InitializeComponent();

        /// <summary>
        /// Carga el reporte de cuentas con mayor saldo en el DataGridView.
        /// </summary>
        private async void btnCuentasSaldo_Click(object sender, EventArgs e)
        {
            var datos = await _svc.CuentasConMayorSaldoAsync();
            dgvReporte.DataSource = datos.Select(d => new
            {
                NumeroCuenta = d.NumeroCuenta,
                Cliente = d.Cliente,
                Saldo = d.Saldo.ToString("C2")
            }).ToList();
            lblReporte.Text = "Reporte: Cuentas con mayor saldo";
            _reporteActivo = "cuentas_saldo";
        }

        /// <summary>
        /// Carga el reporte de clientes con más movimientos.
        /// </summary>
        private async void btnMovimientos_Click(object sender, EventArgs e)
        {
            var datos = await _svc.ClientesConMasMovimientosAsync();
            dgvReporte.DataSource = datos.Select(d => new
            {
                Cliente = d.Cliente,
                Movimientos = d.Movimientos
            }).ToList();
            lblReporte.Text = "Reporte: Clientes con mas movimientos";
            _reporteActivo = "movimientos";
        }

        /// <summary>
        /// Carga el reporte de créditos pendientes de aprobación.
        /// </summary>
        private async void btnCreditosPendientes_Click(object sender, EventArgs e)
        {
            var datos = await _svc.CreditosPendientesAsync();
            dgvReporte.DataSource = datos.Select(d => new
            {
                ID = d.Id,
                Cliente = d.Cliente,
                Monto = d.Monto.ToString("C2"),
                Tipo = d.Tipo
            }).ToList();
            lblReporte.Text = "Reporte: Creditos pendientes";
            _reporteActivo = "creditos_pendientes";
        }

        /// <summary>
        /// Exporta el reporte activo a formato CSV.
        /// </summary>
        private async void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_reporteActivo)) { MostrarError("Genere un reporte primero."); return; }
            try
            {
                string contenido = _reporteActivo == "cuentas_saldo"
                    ? await _svc.GenerarCsvCuentasSaldoAsync()
                    : await _svc.GenerarCsvMovimientosAsync();
                await _svc.ExportarCsvAsync(contenido, _reporteActivo);
                MessageBox.Show("Reporte exportado a CSV exitosamente.", "Exportacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Exporta el reporte activo a formato TXT.
        /// </summary>
        private async void btnExportarTxt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_reporteActivo)) { MostrarError("Genere un reporte primero."); return; }
            try
            {
                string contenido = _reporteActivo == "cuentas_saldo"
                    ? await _svc.GenerarTxtCuentasSaldoAsync()
                    : await _svc.GenerarTxtMovimientosAsync();
                await _svc.ExportarTxtAsync(contenido, _reporteActivo);
                MessageBox.Show("Reporte exportado a TXT exitosamente.", "Exportacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Almacena el nombre del reporte activo para las exportaciones.
        /// </summary>
        private string _reporteActivo = "";

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
