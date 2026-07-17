using CapaEntidad.Excepciones;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de solicitud y seguimiento de créditos.
    /// Muestra el historial de créditos del cliente y permite solicitar nuevos créditos
    /// (Personal, Hipotecario, Empresarial) con simulación de cuotas.
    /// </summary>
    public partial class FormCreditos : Form
    {
        private readonly CreditoServicio _svc = FabricaServicios.ObtenerCreditoServicio();
        private readonly string _idCliente = SesionActual.ClienteLogueado!.Identificacion;

        public FormCreditos() => InitializeComponent();

        /// <summary>
        /// Al cargar, muestra los créditos del cliente logueado.
        /// </summary>
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await CargarMisCreditosAsync();
        }

        /// <summary>
        /// Carga los créditos del cliente en el DataGridView con formato legible.
        /// </summary>
        private async Task CargarMisCreditosAsync()
        {
            var creditos = await _svc.ObtenerPorClienteAsync(_idCliente);
            dgvCreditos.DataSource = creditos.Select(c => new
            {
                ID = c.Id,
                Tipo = c.ObtenerTipo(),
                Monto = c.MontoSolicitado.ToString("C2"),
                Plazo = $"{c.PlazoMeses} meses",
                Cuota = c.CalcularCuotaMensual().ToString("C2"),
                Total = c.CalcularTotalAPagar().ToString("C2"),
                Estado = c.Estado.ToString(),
                Fecha = c.FechaSolicitud.ToString("dd/MM/yyyy")
            }).ToList();
        }

        /// <summary>
        /// Solicita un nuevo crédito con los datos ingresados (tipo, monto, plazo, info adicional).
        /// Muestra un resumen del crédito incluyendo cuota mensual y total a pagar.
        /// </summary>
        private async void btnSolicitar_Click(object sender, EventArgs e)
        {
            string tipo = cmbTipo.SelectedItem?.ToString()?.ToLower() ?? "";
            if (string.IsNullOrEmpty(tipo)) { MostrarError("Seleccione el tipo de credito."); return; }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
            { MostrarError("Ingrese un monto valido."); return; }

            if (cmbPlazo.SelectedItem == null || !int.TryParse(cmbPlazo.SelectedItem.ToString(), out int plazo) || plazo <= 0)
            { MostrarError("Seleccione un plazo en meses."); return; }

            try
            {
                var credito = await _svc.SolicitarCreditoAsync(_idCliente, tipo, monto, plazo, txtInfoAdicional.Text.Trim());
                MessageBox.Show(
                    $"Credito {credito.ObtenerTipo()} solicitado.\n" +
                    $"Monto: {monto:C2} | Plazo: {plazo} meses\n" +
                    $"Cuota mensual estimada: {credito.CalcularCuotaMensual():C2}\n" +
                    $"Total a pagar: {credito.CalcularTotalAPagar():C2}\n" +
                    $"Estado: Pendiente de aprobacion",
                    "Solicitud registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarMisCreditosAsync();
            }
            catch (Exception ex)
            {
                await FabricaServicios.ObtenerLog().RegistrarErrorAsync(ex);
                MostrarError(ex.Message);
            }
        }

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
