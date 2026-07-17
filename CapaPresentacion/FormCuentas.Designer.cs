namespace CapaPresentacion
{
    partial class FormCuentas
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
            lblTitulo      = new Label();
            dgvCuentas     = new DataGridView();
            lblTipo        = new Label(); cmbTipoCuenta = new ComboBox();
            lblSaldo       = new Label(); txtSaldoInicial = new TextBox();
            btnAbrirCuenta = new Button();
            btnVerSaldo    = new Button();
            btnBloquear    = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).BeginInit();
            SuspendLayout();

            ClientSize = new Size(680, 460);
            Text = "Mis Cuentas Bancarias";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            lblTitulo.Text = "Mis Cuentas Bancarias";
            lblTitulo.Font = Tema.FuenteTitulo(14F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Size = new Size(660, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            dgvCuentas.Location = new Point(10, 50);
            dgvCuentas.Size = new Size(660, 220);
            dgvCuentas.ReadOnly = true;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCuentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCuentas.AllowUserToAddRows = false;
            dgvCuentas.RowHeadersVisible = false;
            Tema.EstilizarGrid(dgvCuentas);

            lblTipo.Text = "Tipo de cuenta:";
            lblTipo.Location = new Point(10, 285);
            lblTipo.Size = new Size(120, 20);
            lblTipo.Font = Tema.FuenteTexto(9F);
            lblTipo.ForeColor = Tema.TextoOscuro;
            cmbTipoCuenta.Location = new Point(135, 282);
            cmbTipoCuenta.Size = new Size(160, 26);
            cmbTipoCuenta.Font = Tema.FuenteTexto(9F);
            cmbTipoCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoCuenta.Items.AddRange(new object[]{ "Ahorros", "Corriente" });

            lblSaldo.Text = "Saldo inicial:";
            lblSaldo.Location = new Point(310, 285);
            lblSaldo.Size = new Size(100, 20);
            lblSaldo.Font = Tema.FuenteTexto(9F);
            lblSaldo.ForeColor = Tema.TextoOscuro;
            txtSaldoInicial.Text = "0";
            txtSaldoInicial.Location = new Point(415, 282);
            txtSaldoInicial.Size = new Size(110, 26);
            txtSaldoInicial.Font = Tema.FuenteTexto(9F);
            txtSaldoInicial.TextAlign = HorizontalAlignment.Right;

            btnAbrirCuenta.Text = "Abrir Cuenta";
            btnAbrirCuenta.Location = new Point(10, 320);
            btnAbrirCuenta.Size = new Size(140, 36);
            Tema.EstilizarBoton(btnAbrirCuenta, Tema.VerdeMedio, 9F);
            btnAbrirCuenta.Click += btnAbrirCuenta_Click;

            btnVerSaldo.Text = "Ver Saldo / Interés";
            btnVerSaldo.Location = new Point(165, 320);
            btnVerSaldo.Size = new Size(165, 36);
            Tema.EstilizarBoton(btnVerSaldo, Tema.Azul, 9F);
            btnVerSaldo.Click += btnVerSaldo_Click;

            btnBloquear.Text = "Bloquear / Desbloquear";
            btnBloquear.Location = new Point(345, 320);
            btnBloquear.Size = new Size(200, 36);
            Tema.EstilizarBoton(btnBloquear, Tema.Rojo, 9F);
            btnBloquear.Click += btnBloquear_Click;

            Controls.AddRange(new Control[]{
                lblTitulo, dgvCuentas, lblTipo, cmbTipoCuenta,
                lblSaldo, txtSaldoInicial, btnAbrirCuenta, btnVerSaldo, btnBloquear
            });
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo, lblTipo, lblSaldo;
        private DataGridView dgvCuentas;
        private ComboBox cmbTipoCuenta;
        private TextBox txtSaldoInicial;
        private Button btnAbrirCuenta, btnVerSaldo, btnBloquear;
    }
}
