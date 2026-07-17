using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Panel principal del sistema bancario AndesBank.
    /// Muestra un menú de opciones diferente según el rol del usuario:
    /// Administrador: Gestión Clientes, Reportes, Aprobar Créditos.
    /// Cliente: Mis Cuentas, Transacciones, Mis Créditos.
    /// </summary>
    public partial class FormDashboard : Form
    {
        public FormDashboard() => InitializeComponent();

        /// <summary>
        /// Configura la bienvenida personalizada y muestra/oculta botones según el rol.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var cliente = SesionActual.ClienteLogueado!;
            lblBienvenida.Text = $"Bienvenido/a, {cliente.NombreCompleto}  •  Rol: {cliente.Rol}";

            // Muestra botones según el rol del usuario
            if (SesionActual.EsAdministrador)
            {
                // Admin solo ve: Gestión Clientes, Reportes, Aprobar Créditos
                btnCuentas.Visible = false;
                btnTransacciones.Visible = false;
                btnMisCreditos.Visible = false;
                btnGestionUsuarios.Visible = false;

                btnGestionClientes.Visible = true;
                btnReportes.Visible = true;
                btnGestionCreditos.Visible = true;
            }
            else
            {
                // Cliente solo ve: Mis Cuentas, Transacciones, Mis Créditos
                btnCuentas.Visible = true;
                btnTransacciones.Visible = true;
                btnMisCreditos.Visible = true;

                btnGestionClientes.Visible = false;
                btnGestionCreditos.Visible = false;
                btnReportes.Visible = false;
                btnGestionUsuarios.Visible = false;
            }
        }

        private void btnCuentas_Click(object sender, EventArgs e) => new FormCuentas().ShowDialog(this);
        private void btnTransacciones_Click(object sender, EventArgs e) => new FormTransacciones().ShowDialog(this);
        private void btnMisCreditos_Click(object sender, EventArgs e) => new FormCreditos().ShowDialog(this);
        private void btnGestionClientes_Click(object sender, EventArgs e) => new FormGestionClientes().ShowDialog(this);
        private void btnGestionCreditos_Click(object sender, EventArgs e) => new FormGestionCreditos().ShowDialog(this);
        private void btnReportes_Click(object sender, EventArgs e) => new FormReportes().ShowDialog(this);
        private void btnGestionUsuarios_Click(object sender, EventArgs e) => new FormGestionUsuarios().ShowDialog(this);

        /// <summary>
        /// Cierra la sesión actual y regresa al formulario de login.
        /// </summary>
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            SesionActual.CerrarSesion();
            var login = new FormLogin();
            login.Show();
            this.Close();
        }
    }
}
