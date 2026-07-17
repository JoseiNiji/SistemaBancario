using CapaEntidad;
using CapaEntidad.Excepciones;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de gestión de cuentas bancarias del cliente.
    /// Permite crear cuentas (Ahorros, Corriente, Empresarial), consultar saldo/interés,
    /// y bloquear/desbloquear cuentas (solo administradores).
    /// </summary>
    public partial class FormCuentas : Form
    {
        private readonly CuentaServicio _svc = FabricaServicios.ObtenerCuentaServicio();
        private readonly string _idCliente = SesionActual.ClienteLogueado!.Identificacion;

        public FormCuentas() => InitializeComponent();

        /// <summary>
        /// Al cargar el formulario, se listan las cuentas del cliente logueado.
        /// </summary>
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await CargarCuentasAsync();
        }

        /// <summary>
        /// Carga las cuentas del cliente en el DataGridView con formato moneda y fecha.
        /// </summary>
        private async Task CargarCuentasAsync()
        {
            var cuentas = await _svc.ObtenerPorClienteAsync(_idCliente);
            dgvCuentas.DataSource = cuentas.Select(c => new
            {
                Numero = c.NumeroCuenta,
                Tipo = c.GetType().Name.Replace("Cuenta", ""),
                Saldo = c.Saldo.ToString("C2"),
                Bloqueada = c.EstaBloqueada ? "Si" : "No",
                Creacion = c.FechaCreacion.ToString("dd/MM/yyyy")
            }).ToList();
        }

        /// <summary>
        /// Crea una nueva cuenta bancaria del tipo seleccionado con el saldo inicial indicado.
        /// </summary>
        private async void btnAbrirCuenta_Click(object sender, EventArgs e)
        {
            string tipo = cmbTipoCuenta.SelectedItem?.ToString()?.ToLower() ?? "";
            if (string.IsNullOrEmpty(tipo)) { MostrarError("Seleccione un tipo de cuenta."); return; }

            if (!decimal.TryParse(txtSaldoInicial.Text, out decimal saldo) || saldo < 0)
            {
                MostrarError("Ingrese un saldo inicial valido (mayor o igual a 0)."); return;
            }

            try
            {
                var cuenta = await _svc.CrearCuentaAsync(_idCliente, tipo, saldo);
                MessageBox.Show($"Cuenta '{cuenta.NumeroCuenta}' creada exitosamente.", "Exito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarCuentasAsync();
            }
            catch (Exception ex)
            {
                await FabricaServicios.ObtenerLog().RegistrarErrorAsync(ex);
                MostrarError(ex.Message);
            }
        }

        /// <summary>
        /// Muestra el saldo actual y el interés mensual estimado de la cuenta seleccionada.
        /// </summary>
        private async void btnVerSaldo_Click(object sender, EventArgs e)
        {
            if (!ObtenerNumeroCuentaSeleccionada(out string numCuenta)) return;
            try
            {
                var cuenta = await _svc.ObtenerPorNumeroAsync(numCuenta);
                decimal interes = cuenta.CalcularInteres();
                string extra = interes > 0 ? $"\nInteres mensual estimado: {interes:C2}" : "";
                MessageBox.Show($"Cuenta: {cuenta.NumeroCuenta}\nSaldo: {cuenta.Saldo:C2}{extra}",
                    "Consulta de Saldo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Bloquea o desbloquea la cuenta seleccionada (solo administradores).
        /// </summary>
        private async void btnBloquear_Click(object sender, EventArgs e)
        {
            if (!SesionActual.EsAdministrador) { MostrarError("Solo el Administrador puede bloquear cuentas."); return; }
            if (!ObtenerNumeroCuentaSeleccionada(out string numCuenta)) return;
            try
            {
                var cuenta = await _svc.ObtenerPorNumeroAsync(numCuenta);
                bool nuevoEstado = !cuenta.EstaBloqueada;
                await _svc.CambiarBloqueoAsync(numCuenta, nuevoEstado);
                MessageBox.Show($"Cuenta {(nuevoEstado ? "bloqueada" : "desbloqueada")} correctamente.", "Exito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarCuentasAsync();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Obtiene el número de la cuenta seleccionada en el DataGridView.
        /// </summary>
        private bool ObtenerNumeroCuentaSeleccionada(out string numeroCuenta)
        {
            numeroCuenta = "";
            if (dgvCuentas.SelectedRows.Count == 0)
            {
                MostrarError("Seleccione una cuenta de la lista.");
                return false;
            }
            numeroCuenta = dgvCuentas.SelectedRows[0].Cells["Numero"].Value?.ToString() ?? "";
            return true;
        }

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
