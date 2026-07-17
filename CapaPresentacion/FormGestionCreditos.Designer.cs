namespace CapaPresentacion
{
    partial class FormGestionCreditos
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
            lblTitulo   = new Label();
            dgvCreditos = new DataGridView();
            btnAprobar  = new Button();
            btnRechazar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCreditos).BeginInit();
            SuspendLayout();

            ClientSize = new Size(750, 400);
            Text = "Aprobación de Créditos (Administrador)";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            lblTitulo.Text = "Créditos Pendientes de Aprobación";
            lblTitulo.Font = Tema.FuenteTitulo(13F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Size = new Size(730, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            dgvCreditos.Location = new Point(10, 50);
            dgvCreditos.Size = new Size(730, 270);
            dgvCreditos.ReadOnly = true;
            dgvCreditos.AllowUserToAddRows = false;
            dgvCreditos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCreditos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCreditos.RowHeadersVisible = false;
            Tema.EstilizarGrid(dgvCreditos);

            btnAprobar.Text = "✅ Aprobar Crédito";
            btnAprobar.Location = new Point(10, 335);
            btnAprobar.Size = new Size(200, 40);
            Tema.EstilizarBoton(btnAprobar, Tema.VerdeMedio, 10F);
            btnAprobar.Click += btnAprobar_Click;

            btnRechazar.Text = "❌ Rechazar Crédito";
            btnRechazar.Location = new Point(230, 335);
            btnRechazar.Size = new Size(200, 40);
            Tema.EstilizarBoton(btnRechazar, Tema.Rojo, 10F);
            btnRechazar.Click += btnRechazar_Click;

            Controls.AddRange(new Control[]{ lblTitulo, dgvCreditos, btnAprobar, btnRechazar });
            ((System.ComponentModel.ISupportInitialize)dgvCreditos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvCreditos;
        private Button btnAprobar, btnRechazar;
    }
}
