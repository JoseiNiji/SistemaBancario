namespace CapaPresentacion
{
    partial class FormLogin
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
            lblUsuario = new Label();
            lblUsuarioReq = new Label();
            txtUsuario = new TextBox();
            lblPassword = new Label();
            lblPasswordReq = new Label();
            txtPassword = new TextBox();
            btnIngresar = new Button();
            btnRegistrarse = new Button();
            SuspendLayout();

            lblTitulo.Text = "🏦 Sistema Bancario Inteligente";
            lblTitulo.Font = Tema.FuenteTitulo(15F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(12, 20);
            lblTitulo.Size = new Size(376, 36);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            lblUsuario.Text = "Nombre de usuario:";
            lblUsuario.Location = new Point(20, 75);
            lblUsuario.Size = new Size(140, 20);
            lblUsuario.Font = Tema.FuenteTexto(9F);
            lblUsuario.ForeColor = Tema.TextoOscuro;

            lblUsuarioReq.Text = "*";
            lblUsuarioReq.ForeColor = Tema.Rojo;
            lblUsuarioReq.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblUsuarioReq.Location = new Point(160, 75);
            lblUsuarioReq.Size = new Size(12, 20);

            txtUsuario.Location = new Point(20, 98);
            txtUsuario.Size = new Size(360, 26);
            txtUsuario.Font = Tema.FuenteTexto(10F);
            txtUsuario.PlaceholderText = "Ingresa tu usuario";
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;

            lblPassword.Text = "Contraseña:";
            lblPassword.Location = new Point(20, 135);
            lblPassword.Size = new Size(90, 20);
            lblPassword.Font = Tema.FuenteTexto(9F);
            lblPassword.ForeColor = Tema.TextoOscuro;

            lblPasswordReq.Text = "*";
            lblPasswordReq.ForeColor = Tema.Rojo;
            lblPasswordReq.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblPasswordReq.Location = new Point(110, 135);
            lblPasswordReq.Size = new Size(12, 20);

            txtPassword.Location = new Point(20, 158);
            txtPassword.Size = new Size(360, 26);
            txtPassword.Font = Tema.FuenteTexto(10F);
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Ingresa tu contraseña";
            txtPassword.BorderStyle = BorderStyle.FixedSingle;

            btnIngresar.Text = "Ingresar al Sistema";
            btnIngresar.Location = new Point(20, 200);
            btnIngresar.Size = new Size(170, 38);
            Tema.EstilizarBoton(btnIngresar, Tema.VerdeOscuro, 10F);
            btnIngresar.Click += btnIngresar_Click;

            btnRegistrarse.Text = "Registrarse";
            btnRegistrarse.Location = new Point(210, 200);
            btnRegistrarse.Size = new Size(170, 38);
            Tema.EstilizarBoton(btnRegistrarse, Tema.VerdeClaro, 10F);
            btnRegistrarse.Click += btnRegistrarse_Click;

            ClientSize = new Size(400, 300);
            Text = "Sistema Bancario AndesBank";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblUsuario, lblUsuarioReq, txtUsuario,
                lblPassword, lblPasswordReq, txtPassword,
                btnIngresar, btnRegistrarse
            });
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblUsuarioReq;
        private TextBox txtUsuario;
        private Label lblPassword;
        private Label lblPasswordReq;
        private TextBox txtPassword;
        private Button btnIngresar;
        private Button btnRegistrarse;
    }
}
