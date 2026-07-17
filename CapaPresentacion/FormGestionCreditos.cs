using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de aprobación de créditos para administradores.
    /// Muestra los créditos pendientes y permite aprobarlos o rechazarlos.
    /// </summary>
    public partial class FormGestionCreditos : Form
    {
        private readonly CreditoServicio _svc = FabricaServicios.ObtenerCreditoServicio();
        private readonly string _idAdmin = SesionActual.ClienteLogueado!.Identificacion;

        public FormGestionCreditos() => InitializeComponent();

        /// <summary>
        /// Al cargar, obtiene la lista de créditos pendientes de aprobación.
        /// </summary>
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await CargarPendientesAsync();
        }

        /// <summary>
        /// Carga solo los créditos en estado Pendiente en el DataGridView.
        /// </summary>
        private async Task CargarPendientesAsync()
        {
            var pendientes = await _svc.ObtenerPendientesAsync();
            dgvCreditos.DataSource = pendientes.Select(c => new
            {
                ID = c.Id,
                Cliente = c.IdentificacionCliente,
                Tipo = c.ObtenerTipo(),
                Monto = c.MontoSolicitado.ToString("C2"),
                Plazo = $"{c.PlazoMeses} meses",
                Cuota = c.CalcularCuotaMensual().ToString("C2"),
                Fecha = c.FechaSolicitud.ToString("dd/MM/yyyy")
            }).ToList();
        }

        /// <summary>
        /// Aprueba el crédito seleccionado (solo créditos pendientes).
        /// </summary>
        private async void btnAprobar_Click(object sender, EventArgs e)
        {
            if (!ObtenerIdCredito(out string id)) return;
            try
            {
                await _svc.AprobarCreditoAsync(id, _idAdmin);
                MessageBox.Show($"Credito {id} aprobado.", "Aprobacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarPendientesAsync();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Rechaza el crédito seleccionado.
        /// </summary>
        private async void btnRechazar_Click(object sender, EventArgs e)
        {
            if (!ObtenerIdCredito(out string id)) return;
            try
            {
                await _svc.RechazarCreditoAsync(id, _idAdmin);
                MessageBox.Show($"Credito {id} rechazado.", "Rechazo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarPendientesAsync();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Obtiene el ID del crédito seleccionado en el DataGridView.
        /// </summary>
        private bool ObtenerIdCredito(out string id)
        {
            id = "";
            if (dgvCreditos.SelectedRows.Count == 0)
            { MostrarError("Seleccione un credito."); return false; }
            id = dgvCreditos.SelectedRows[0].Cells["ID"].Value?.ToString() ?? "";
            return true;
        }

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
