namespace CapaPresentacion
{
    partial class FormRegistroCliente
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
            lblId = new Label(); txtId = new TextBox(); lblReqId = new Label();
            lblNombre = new Label(); txtNombre = new TextBox(); lblReqNombre = new Label();
            lblApellido = new Label(); txtApellido = new TextBox(); lblReqApellido = new Label();
            lblCorreo = new Label(); txtCorreo = new TextBox(); lblReqCorreo = new Label();
            lblTelefono = new Label(); txtTelefono = new TextBox();
            lblDir = new Label(); txtDireccion = new TextBox();
            lblUsuario = new Label(); txtUsuario = new TextBox(); lblReqUsuario = new Label();
            lblPassword = new Label(); txtPassword = new TextBox(); lblReqPassword = new Label();
            lblConfirmar = new Label(); txtConfirmarPassword = new TextBox(); lblReqConfirmar = new Label();
            btnGuardar = new Button(); btnCancelar = new Button();
            SuspendLayout();

            ClientSize = new Size(450, 610);
            Text = "Registro de Cliente";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);
            AutoScroll = true;

            lblTitulo.Text = "Registro de Cliente";
            lblTitulo.Font = Tema.FuenteTitulo(14F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 15);
            lblTitulo.Size = new Size(420, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            int y = 60, gap = 46;
            int asteriscoX = 150;

            lblId.Text = "Cédula (10 dígitos):";
            lblId.Location = new Point(20, y);
            lblId.Size = new Size(410, 18);
            lblId.Font = Tema.FuenteTexto(9F);
            lblId.ForeColor = Tema.TextoOscuro;
            txtId.Location = new Point(20, y + 20);
            txtId.Size = new Size(410, 24);
            txtId.Font = Tema.FuenteTexto(10F);
            y += gap;
            lblReqId.Text = "*";
            lblReqId.ForeColor = Tema.Rojo;
            lblReqId.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblReqId.Location = new Point(asteriscoX, y - gap);
            lblReqId.Size = new Size(12, 20);
            txtId.MaxLength = 10;

            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(20, y);
            lblNombre.Size = new Size(410, 18);
            lblNombre.Font = Tema.FuenteTexto(9F);
            lblNombre.ForeColor = Tema.TextoOscuro;
            txtNombre.Location = new Point(20, y + 20);
            txtNombre.Size = new Size(410, 24);
            txtNombre.Font = Tema.FuenteTexto(10F);
            y += gap;
            lblReqNombre.Text = "*";
            lblReqNombre.ForeColor = Tema.Rojo;
            lblReqNombre.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblReqNombre.Location = new Point(asteriscoX, y - gap);
            lblReqNombre.Size = new Size(12, 20);

            lblApellido.Text = "Apellido:";
            lblApellido.Location = new Point(20, y);
            lblApellido.Size = new Size(410, 18);
            lblApellido.Font = Tema.FuenteTexto(9F);
            lblApellido.ForeColor = Tema.TextoOscuro;
            txtApellido.Location = new Point(20, y + 20);
            txtApellido.Size = new Size(410, 24);
            txtApellido.Font = Tema.FuenteTexto(10F);
            y += gap;
            lblReqApellido.Text = "*";
            lblReqApellido.ForeColor = Tema.Rojo;
            lblReqApellido.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblReqApellido.Location = new Point(asteriscoX, y - gap);
            lblReqApellido.Size = new Size(12, 20);

            lblCorreo.Text = "Correo electrónico:";
            lblCorreo.Location = new Point(20, y);
            lblCorreo.Size = new Size(410, 18);
            lblCorreo.Font = Tema.FuenteTexto(9F);
            lblCorreo.ForeColor = Tema.TextoOscuro;
            txtCorreo.Location = new Point(20, y + 20);
            txtCorreo.Size = new Size(410, 24);
            txtCorreo.Font = Tema.FuenteTexto(10F);
            y += gap;
            lblReqCorreo.Text = "*";
            lblReqCorreo.ForeColor = Tema.Rojo;
            lblReqCorreo.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblReqCorreo.Location = new Point(asteriscoX, y - gap);
            lblReqCorreo.Size = new Size(12, 20);

            lblTelefono.Text = "Teléfono:";
            lblTelefono.Location = new Point(20, y);
            lblTelefono.Size = new Size(410, 18);
            lblTelefono.Font = Tema.FuenteTexto(9F);
            lblTelefono.ForeColor = Tema.TextoOscuro;
            txtTelefono.Location = new Point(20, y + 20);
            txtTelefono.Size = new Size(410, 24);
            txtTelefono.Font = Tema.FuenteTexto(10F);
            y += gap;

            lblDir.Text = "Dirección:";
            lblDir.Location = new Point(20, y);
            lblDir.Size = new Size(410, 18);
            lblDir.Font = Tema.FuenteTexto(9F);
            lblDir.ForeColor = Tema.TextoOscuro;
            txtDireccion.Location = new Point(20, y + 20);
            txtDireccion.Size = new Size(410, 24);
            txtDireccion.Font = Tema.FuenteTexto(10F);
            y += gap;

            lblUsuario.Text = "Nombre de usuario:";
            lblUsuario.Location = new Point(20, y);
            lblUsuario.Size = new Size(410, 18);
            lblUsuario.Font = Tema.FuenteTexto(9F);
            lblUsuario.ForeColor = Tema.TextoOscuro;
            txtUsuario.Location = new Point(20, y + 20);
            txtUsuario.Size = new Size(410, 24);
            txtUsuario.Font = Tema.FuenteTexto(10F);
            y += gap;
            lblReqUsuario.Text = "*";
            lblReqUsuario.ForeColor = Tema.Rojo;
            lblReqUsuario.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblReqUsuario.Location = new Point(asteriscoX, y - gap);
            lblReqUsuario.Size = new Size(12, 20);

            lblPassword.Text = "Contraseña:";
            lblPassword.Location = new Point(20, y);
            lblPassword.Size = new Size(410, 18);
            lblPassword.Font = Tema.FuenteTexto(9F);
            lblPassword.ForeColor = Tema.TextoOscuro;
            txtPassword.Location = new Point(20, y + 20);
            txtPassword.Size = new Size(410, 24);
            txtPassword.Font = Tema.FuenteTexto(10F);
            txtPassword.PasswordChar = '●';
            y += gap;
            lblReqPassword.Text = "*";
            lblReqPassword.ForeColor = Tema.Rojo;
            lblReqPassword.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblReqPassword.Location = new Point(asteriscoX, y - gap);
            lblReqPassword.Size = new Size(12, 20);

            lblConfirmar.Text = "Confirmar contraseña:";
            lblConfirmar.Location = new Point(20, y);
            lblConfirmar.Size = new Size(410, 18);
            lblConfirmar.Font = Tema.FuenteTexto(9F);
            lblConfirmar.ForeColor = Tema.TextoOscuro;
            txtConfirmarPassword.Location = new Point(20, y + 20);
            txtConfirmarPassword.Size = new Size(410, 24);
            txtConfirmarPassword.Font = Tema.FuenteTexto(10F);
            txtConfirmarPassword.PasswordChar = '●';
            y += gap;
            lblReqConfirmar.Text = "*";
            lblReqConfirmar.ForeColor = Tema.Rojo;
            lblReqConfirmar.Font = new Font(Tema.NombreFuente, 11F, FontStyle.Bold);
            lblReqConfirmar.Location = new Point(asteriscoX, y - gap);
            lblReqConfirmar.Size = new Size(12, 20);

            y += gap;

            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(20, y + 5);
            btnGuardar.Size = new Size(120, 36);
            Tema.EstilizarBoton(btnGuardar, Tema.VerdeOscuro, 9F);
            btnGuardar.Click += btnGuardar_Click;

            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(300, y + 5);
            btnCancelar.Size = new Size(120, 36);
            Tema.EstilizarBoton(btnCancelar, Tema.TextoTenue, 9F);
            btnCancelar.Click += btnCancelar_Click;

            Controls.AddRange(new Control[]{
                lblTitulo, lblId, lblReqId, txtId, lblNombre, lblReqNombre, txtNombre,
                lblApellido, lblReqApellido, txtApellido, lblCorreo, lblReqCorreo, txtCorreo,
                lblTelefono,txtTelefono,
                lblDir,txtDireccion, lblUsuario, lblReqUsuario, txtUsuario,
                lblPassword, lblReqPassword, txtPassword,
                lblConfirmar, lblReqConfirmar, txtConfirmarPassword,
                btnGuardar,btnCancelar
            });
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo, lblId, lblNombre, lblApellido, lblCorreo, lblTelefono, lblDir;
        private Label lblUsuario, lblPassword, lblConfirmar;
        private Label lblReqId, lblReqNombre, lblReqApellido, lblReqCorreo, lblReqUsuario, lblReqPassword, lblReqConfirmar;
        private TextBox txtId, txtNombre, txtApellido, txtCorreo, txtTelefono, txtDireccion;
        private TextBox txtUsuario, txtPassword, txtConfirmarPassword;
        private Button btnGuardar, btnCancelar;
    }
}
