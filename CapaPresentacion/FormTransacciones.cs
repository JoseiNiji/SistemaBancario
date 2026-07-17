using CapaEntidad.Excepciones;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de operaciones transaccionales.
    /// Permite depositar, retirar y transferir fondos entre cuentas,
    /// además de consultar el historial de movimientos.
    /// </summary>
    public partial class FormTransacciones : Form
    {
        private readonly CuentaServicio _svc = FabricaServicios.ObtenerCuentaServicio();
        private readonly string _idCliente = SesionActual.ClienteLogueado!.Identificacion;

        public FormTransacciones() => InitializeComponent();

        /// <summary>
        /// Al cargar, llena el ComboBox con las cuentas del cliente.
        /// </summary>
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await CargarCuentasComboAsync();
        }

        /// <summary>
        /// Obtiene las cuentas del cliente para el selector de cuenta origen.
        /// </summary>
        private async Task CargarCuentasComboAsync()
        {
            var cuentas = await _svc.ObtenerPorClienteAsync(_idCliente);
            cmbCuenta.DataSource = cuentas.Select(c => c.NumeroCuenta).ToList();
        }

        /// <summary>
        /// Realiza un depósito en la cuenta seleccionada.
        /// </summary>
        private async void btnDepositar_Click(object sender, EventArgs e) =>
            await EjecutarOperacionAsync(async () =>
            {
                decimal monto = ParsearMonto(txtMonto.Text);
                await _svc.DepositarAsync(cmbCuenta.Text, monto, "Deposito en ventanilla");
                Exito($"Deposito de {monto:C2} realizado con exito.");
            });

        /// <summary>
        /// Realiza un retiro desde la cuenta seleccionada.
        /// </summary>
        private async void btnRetirar_Click(object sender, EventArgs e) =>
            await EjecutarOperacionAsync(async () =>
            {
                decimal monto = ParsearMonto(txtMonto.Text);
                await _svc.RetirarAsync(cmbCuenta.Text, monto, "Retiro en ventanilla");
                Exito($"Retiro de {monto:C2} realizado con exito.");
            });

        /// <summary>
        /// Transfiere fondos desde la cuenta origen a la cuenta destino.
        /// </summary>
        private async void btnTransferir_Click(object sender, EventArgs e) =>
            await EjecutarOperacionAsync(async () =>
            {
                string destino = txtCuentaDestino.Text.Trim();
                if (string.IsNullOrWhiteSpace(destino)) throw new ArgumentException("Ingrese una cuenta destino.");
                decimal monto = ParsearMonto(txtMonto.Text);
                await _svc.TransferirAsync(cmbCuenta.Text, destino, monto);
                Exito($"Transferencia de {monto:C2} realizada con exito.");
            });

        /// <summary>
        /// Muestra el historial de transacciones de la cuenta seleccionada.
        /// </summary>
        private async void btnHistorial_Click(object sender, EventArgs e)
        {
            if (cmbCuenta.SelectedItem == null) { MostrarError("Seleccione una cuenta."); return; }
            var historial = await _svc.ObtenerHistorialAsync(cmbCuenta.Text);
            dgvHistorial.DataSource = historial.Select(t => new
            {
                ID = t.Id,
                Tipo = t.ObtenerTipo(),
                Monto = t.Monto.ToString("C2"),
                Fecha = t.Fecha.ToString("dd/MM/yyyy HH:mm"),
                Descripcion = t.Descripcion
            }).ToList();
        }

        /// <summary>
        /// Ejecuta una operación bancaria manejando excepciones específicas del dominio.
        /// </summary>
        private async Task EjecutarOperacionAsync(Func<Task> accion)
        {
            try { await accion(); }
            catch (SaldoInsuficienteException ex) { MostrarError(ex.Message); }
            catch (CuentaBloqueadaException ex) { MostrarError(ex.Message); }
            catch (CuentaNoEncontradaException ex) { MostrarError(ex.Message); }
            catch (MontoInvalidoException ex) { MostrarError(ex.Message); }
            catch (ArgumentException ex) { MostrarError(ex.Message); }
            catch (Exception ex)
            {
                await FabricaServicios.ObtenerLog().RegistrarErrorAsync(ex);
                MostrarError("Error inesperado: " + ex.Message);
            }
        }

        /// <summary>
        /// Convierte un texto a valor decimal usando formato invariable (punto decimal).
        /// </summary>
        private static decimal ParsearMonto(string texto)
        {
            if (!decimal.TryParse(texto.Replace(",", "."),
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out decimal monto) || monto <= 0)
                throw new MontoInvalidoException();
            return monto;
        }

        private static void Exito(string msg) =>
            MessageBox.Show(msg, "Operacion exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
