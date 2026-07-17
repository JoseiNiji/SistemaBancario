namespace CapaPresentacion
{
    partial class FormTransacciones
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
            lblTitulo        = new Label();
            lblCuenta        = new Label(); cmbCuenta        = new ComboBox();
            lblDestino       = new Label(); txtCuentaDestino = new TextBox();
            lblMonto         = new Label(); txtMonto         = new TextBox();
            btnDepositar     = new Button(); btnRetirar   = new Button();
            btnTransferir    = new Button(); btnHistorial = new Button();
            dgvHistorial     = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            SuspendLayout();

            ClientSize = new Size(680, 500);
            Text = "Transacciones";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            lblTitulo.Text = "Operaciones Transaccionales";
            lblTitulo.Font = Tema.FuenteTitulo(14F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Size = new Size(660, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            lblCuenta.Text = "Cuenta origen:";
            lblCuenta.Location = new Point(10, 55);
            lblCuenta.Size = new Size(110, 20);
            lblCuenta.Font = Tema.FuenteTexto(9F);
            lblCuenta.ForeColor = Tema.TextoOscuro;
            cmbCuenta.Location = new Point(125, 52);
            cmbCuenta.Size = new Size(200, 26);
            cmbCuenta.Font = Tema.FuenteTexto(9F);
            cmbCuenta.DropDownStyle = ComboBoxStyle.DropDownList;

            lblDestino.Text = "Cuenta destino:";
            lblDestino.Location = new Point(345, 55);
            lblDestino.Size = new Size(110, 20);
            lblDestino.Font = Tema.FuenteTexto(9F);
            lblDestino.ForeColor = Tema.TextoOscuro;
            txtCuentaDestino.Location = new Point(460, 52);
            txtCuentaDestino.Size = new Size(200, 26);
            txtCuentaDestino.Font = Tema.FuenteTexto(9F);

            lblMonto.Text = "Monto ($):";
            lblMonto.Location = new Point(10, 95);
            lblMonto.Size = new Size(110, 20);
            lblMonto.Font = Tema.FuenteTexto(9F);
            lblMonto.ForeColor = Tema.TextoOscuro;
            txtMonto.Location = new Point(125, 92);
            txtMonto.Size = new Size(200, 26);
            txtMonto.Font = Tema.FuenteTexto(9F);
            txtMonto.TextAlign = HorizontalAlignment.Right;

            btnDepositar.Text = "💰 Depositar";
            btnDepositar.Location = new Point(10, 130);
            btnDepositar.Size = new Size(155, 38);
            Tema.EstilizarBoton(btnDepositar, Tema.VerdeMedio, 9F);
            btnDepositar.Click += btnDepositar_Click;

            btnRetirar.Text = "💸 Retirar";
            btnRetirar.Location = new Point(175, 130);
            btnRetirar.Size = new Size(155, 38);
            Tema.EstilizarBoton(btnRetirar, Tema.Naranja, 9F);
            btnRetirar.Click += btnRetirar_Click;

            btnTransferir.Text = "🔄 Transferir";
            btnTransferir.Location = new Point(340, 130);
            btnTransferir.Size = new Size(155, 38);
            Tema.EstilizarBoton(btnTransferir, Tema.Azul, 9F);
            btnTransferir.Click += btnTransferir_Click;

            btnHistorial.Text = "📜 Ver Historial";
            btnHistorial.Location = new Point(505, 130);
            btnHistorial.Size = new Size(155, 38);
            Tema.EstilizarBoton(btnHistorial, Tema.Purpura, 9F);
            btnHistorial.Click += btnHistorial_Click;

            dgvHistorial.Location = new Point(10, 185);
            dgvHistorial.Size = new Size(660, 290);
            dgvHistorial.ReadOnly = true;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.RowHeadersVisible = false;
            Tema.EstilizarGrid(dgvHistorial);

            Controls.AddRange(new Control[]{
                lblTitulo, lblCuenta, cmbCuenta, lblDestino, txtCuentaDestino,
                lblMonto, txtMonto, btnDepositar, btnRetirar, btnTransferir, btnHistorial, dgvHistorial
            });
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo, lblCuenta, lblDestino, lblMonto;
        private ComboBox cmbCuenta;
        private TextBox txtCuentaDestino;
        private TextBox txtMonto;
        private Button btnDepositar, btnRetirar, btnTransferir, btnHistorial;
        private DataGridView dgvHistorial;
    }
}
