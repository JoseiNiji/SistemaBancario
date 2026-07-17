namespace CapaPresentacion
{
    partial class FormDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblBienvenida = new Label();
            btnCuentas = new Button();
            btnTransacciones = new Button();
            btnMisCreditos = new Button();
            btnGestionClientes = new Button();
            btnGestionCreditos = new Button();
            btnReportes = new Button();
            btnGestionUsuarios = new Button();
            btnCerrarSesion = new Button();
            SuspendLayout();

            ClientSize = new Size(560, 430);
            Text = "Sistema Bancario AndesBank — Panel Principal";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            lblTitulo.Text = "🏦 Sistema Bancario Inteligente";
            lblTitulo.Font = Tema.FuenteTitulo(16F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 15);
            lblTitulo.Size = new Size(540, 35);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            lblBienvenida.Text = "";
            lblBienvenida.Font = Tema.FuenteSubtitulo(10F);
            lblBienvenida.ForeColor = Tema.TextoOscuro;
            lblBienvenida.Location = new Point(10, 55);
            lblBienvenida.Size = new Size(540, 20);
            lblBienvenida.TextAlign = ContentAlignment.MiddleCenter;

            btnCuentas.Text = "🏦 Mis Cuentas";
            btnCuentas.Location = new Point(40, 90);
            btnCuentas.Size = new Size(220, 50);
            Tema.EstilizarBoton(btnCuentas, Tema.VerdeOscuro, 10F);
            btnCuentas.TextAlign = ContentAlignment.MiddleCenter;
            btnCuentas.Click += btnCuentas_Click;

            btnTransacciones.Text = "🔄 Transacciones";
            btnTransacciones.Location = new Point(300, 90);
            btnTransacciones.Size = new Size(220, 50);
            Tema.EstilizarBoton(btnTransacciones, Tema.Azul, 10F);
            btnTransacciones.TextAlign = ContentAlignment.MiddleCenter;
            btnTransacciones.Click += btnTransacciones_Click;

            btnMisCreditos.Text = "💰 Mis Créditos";
            btnMisCreditos.Location = new Point(40, 155);
            btnMisCreditos.Size = new Size(220, 50);
            Tema.EstilizarBoton(btnMisCreditos, Tema.Naranja, 10F);
            btnMisCreditos.TextAlign = ContentAlignment.MiddleCenter;
            btnMisCreditos.Click += btnMisCreditos_Click;

            btnGestionClientes.Text = "👥 Gestión Clientes";
            btnGestionClientes.Location = new Point(300, 155);
            btnGestionClientes.Size = new Size(220, 50);
            Tema.EstilizarBoton(btnGestionClientes, Tema.Purpura, 10F);
            btnGestionClientes.TextAlign = ContentAlignment.MiddleCenter;
            btnGestionClientes.Click += btnGestionClientes_Click;

            btnGestionCreditos.Text = "✅ Aprobar Créditos";
            btnGestionCreditos.Location = new Point(40, 220);
            btnGestionCreditos.Size = new Size(220, 50);
            Tema.EstilizarBoton(btnGestionCreditos, Tema.VerdeMedio, 10F);
            btnGestionCreditos.TextAlign = ContentAlignment.MiddleCenter;
            btnGestionCreditos.Click += btnGestionCreditos_Click;

            btnReportes.Text = "📊 Reportes";
            btnReportes.Location = new Point(300, 220);
            btnReportes.Size = new Size(220, 50);
            Tema.EstilizarBoton(btnReportes, Tema.Rojo, 10F);
            btnReportes.TextAlign = ContentAlignment.MiddleCenter;
            btnReportes.Click += btnReportes_Click;

            btnGestionUsuarios.Text = "👤 Gestión Usuarios";
            btnGestionUsuarios.Location = new Point(40, 285);
            btnGestionUsuarios.Size = new Size(220, 50);
            Tema.EstilizarBoton(btnGestionUsuarios, ColorTranslator.FromHtml("#7A1F1F"), 10F);
            btnGestionUsuarios.TextAlign = ContentAlignment.MiddleCenter;
            btnGestionUsuarios.Click += btnGestionUsuarios_Click;

            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.Location = new Point(200, 355);
            btnCerrarSesion.Size = new Size(160, 38);
            Tema.EstilizarBoton(btnCerrarSesion, Tema.TextoOscuro, 9F);
            btnCerrarSesion.Click += btnCerrarSesion_Click;

            Controls.AddRange(new Control[]{
                lblTitulo, lblBienvenida,
                btnCuentas, btnTransacciones, btnMisCreditos,
                btnGestionClientes, btnGestionCreditos, btnReportes,
                btnGestionUsuarios,
                btnCerrarSesion
            });
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo, lblBienvenida;
        private Button btnCuentas, btnTransacciones, btnMisCreditos;
        private Button btnGestionClientes, btnGestionCreditos, btnReportes, btnGestionUsuarios, btnCerrarSesion;
    }
}
