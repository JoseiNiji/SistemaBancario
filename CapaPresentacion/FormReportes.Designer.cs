namespace CapaPresentacion
{
    partial class FormReportes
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
            lblTitulo              = new Label();
            lblReporte             = new Label();
            dgvReporte             = new DataGridView();
            btnCuentasSaldo        = new Button();
            btnMovimientos         = new Button();
            btnCreditosPendientes  = new Button();
            btnExportarCsv         = new Button();
            btnExportarTxt         = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();

            ClientSize = new Size(750, 500);
            Text = "Reportes Financieros (Administrador)";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            lblTitulo.Text = "Reportes Financieros";
            lblTitulo.Font = Tema.FuenteTitulo(14F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Size = new Size(730, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            btnCuentasSaldo.Text = "📊 Cuentas Mayor Saldo";
            btnCuentasSaldo.Location = new Point(10, 50);
            btnCuentasSaldo.Size = new Size(225, 38);
            Tema.EstilizarBoton(btnCuentasSaldo, Tema.Teal, 9F);
            btnCuentasSaldo.Click += btnCuentasSaldo_Click;

            btnMovimientos.Text = "📈 Clientes + Movimientos";
            btnMovimientos.Location = new Point(250, 50);
            btnMovimientos.Size = new Size(225, 38);
            Tema.EstilizarBoton(btnMovimientos, Tema.Azul, 9F);
            btnMovimientos.Click += btnMovimientos_Click;

            btnCreditosPendientes.Text = "📋 Créditos Pendientes";
            btnCreditosPendientes.Location = new Point(500, 50);
            btnCreditosPendientes.Size = new Size(225, 38);
            Tema.EstilizarBoton(btnCreditosPendientes, Tema.Naranja, 9F);
            btnCreditosPendientes.Click += btnCreditosPendientes_Click;

            lblReporte.Text = "Seleccione un reporte";
            lblReporte.ForeColor = Tema.TextoTenue;
            lblReporte.Font = Tema.FuenteSubtitulo(9F);
            lblReporte.Location = new Point(10, 100);
            lblReporte.Size = new Size(730, 20);

            dgvReporte.Location = new Point(10, 125);
            dgvReporte.Size = new Size(730, 290);
            dgvReporte.ReadOnly = true;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.RowHeadersVisible = false;
            Tema.EstilizarGrid(dgvReporte);

            btnExportarCsv.Text = "⬇️ Exportar CSV";
            btnExportarCsv.Location = new Point(10, 425);
            btnExportarCsv.Size = new Size(180, 40);
            Tema.EstilizarBoton(btnExportarCsv, Tema.VerdeMedio, 10F);
            btnExportarCsv.Click += btnExportarCsv_Click;

            btnExportarTxt.Text = "📄 Exportar TXT";
            btnExportarTxt.Location = new Point(205, 425);
            btnExportarTxt.Size = new Size(180, 40);
            Tema.EstilizarBoton(btnExportarTxt, Tema.Purpura, 10F);
            btnExportarTxt.Click += btnExportarTxt_Click;

            Controls.AddRange(new Control[]{
                lblTitulo, btnCuentasSaldo, btnMovimientos, btnCreditosPendientes,
                lblReporte, dgvReporte, btnExportarCsv, btnExportarTxt
            });
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo, lblReporte;
        private DataGridView dgvReporte;
        private Button btnCuentasSaldo, btnMovimientos, btnCreditosPendientes;
        private Button btnExportarCsv, btnExportarTxt;
    }
}
