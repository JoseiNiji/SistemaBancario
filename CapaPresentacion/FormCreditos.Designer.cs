namespace CapaPresentacion
{
    partial class FormCreditos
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
            dgvCreditos = new DataGridView();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblMonto = new Label();
            txtMonto = new TextBox();
            lblPlazo = new Label();
            cmbPlazo = new ComboBox();
            lblInfo = new Label();
            txtInfoAdicional = new TextBox();
            btnSolicitar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCreditos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 94, 58);
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(680, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Solicitud y Seguimiento de Créditos";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvCreditos
            // 
            dgvCreditos.AllowUserToAddRows = false;
            dgvCreditos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCreditos.ColumnHeadersHeight = 29;
            dgvCreditos.Location = new Point(10, 50);
            dgvCreditos.Name = "dgvCreditos";
            dgvCreditos.ReadOnly = true;
            dgvCreditos.RowHeadersVisible = false;
            dgvCreditos.RowHeadersWidth = 51;
            dgvCreditos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCreditos.Size = new Size(680, 200);
            dgvCreditos.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.Font = new Font("Segoe UI", 9F);
            lblTipo.ForeColor = Color.FromArgb(59, 59, 59);
            lblTipo.Location = new Point(10, 313);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(120, 20);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo de crédito:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 9F);
            cmbTipo.Items.AddRange(new object[] { "Personal", "Hipotecario", "Empresarial" });
            cmbTipo.Location = new Point(136, 310);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(160, 23);
            cmbTipo.TabIndex = 3;
            // 
            // lblMonto
            // 
            lblMonto.Font = new Font("Segoe UI", 9F);
            lblMonto.ForeColor = Color.FromArgb(59, 59, 59);
            lblMonto.Location = new Point(10, 273);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(120, 20);
            lblMonto.TabIndex = 4;
            lblMonto.Text = "Monto solicitado:";
            // 
            // txtMonto
            // 
            txtMonto.Font = new Font("Segoe UI", 9F);
            txtMonto.Location = new Point(136, 273);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(160, 23);
            txtMonto.TabIndex = 5;
            txtMonto.TextAlign = HorizontalAlignment.Right;
            // 
            // lblPlazo
            // 
            lblPlazo.Font = new Font("Segoe UI", 9F);
            lblPlazo.ForeColor = Color.FromArgb(59, 59, 59);
            lblPlazo.Location = new Point(349, 273);
            lblPlazo.Name = "lblPlazo";
            lblPlazo.Size = new Size(88, 20);
            lblPlazo.TabIndex = 6;
            lblPlazo.Text = "Plazo (meses):";
            // 
            // cmbPlazo
            // 
            cmbPlazo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlazo.Font = new Font("Segoe UI", 9F);
            cmbPlazo.Items.AddRange(new object[] { 3, 6, 12, 24, 36, 48 });
            cmbPlazo.Location = new Point(443, 270);
            cmbPlazo.Name = "cmbPlazo";
            cmbPlazo.Size = new Size(100, 23);
            cmbPlazo.TabIndex = 7;
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(59, 59, 59);
            lblInfo.Location = new Point(7, 378);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(115, 20);
            lblInfo.TabIndex = 8;
            lblInfo.Text = "Info adicional:";
            // 
            // txtInfoAdicional
            // 
            txtInfoAdicional.Font = new Font("Segoe UI", 9F);
            txtInfoAdicional.Location = new Point(136, 378);
            txtInfoAdicional.Name = "txtInfoAdicional";
            txtInfoAdicional.Size = new Size(520, 23);
            txtInfoAdicional.TabIndex = 9;
            // 
            // btnSolicitar
            // 
            btnSolicitar.Location = new Point(12, 427);
            btnSolicitar.Name = "btnSolicitar";
            btnSolicitar.Size = new Size(200, 40);
            btnSolicitar.TabIndex = 10;
            btnSolicitar.Text = "Solicitar Crédito";
            btnSolicitar.Click += btnSolicitar_Click;
            // 
            // FormCreditos
            // 
            BackColor = Color.FromArgb(232, 241, 231);
            ClientSize = new Size(700, 500);
            Controls.Add(lblTitulo);
            Controls.Add(dgvCreditos);
            Controls.Add(lblTipo);
            Controls.Add(cmbTipo);
            Controls.Add(lblMonto);
            Controls.Add(txtMonto);
            Controls.Add(lblPlazo);
            Controls.Add(cmbPlazo);
            Controls.Add(lblInfo);
            Controls.Add(txtInfoAdicional);
            Controls.Add(btnSolicitar);
            Font = new Font("Segoe UI", 9F);
            Name = "FormCreditos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mis Créditos";
            ((System.ComponentModel.ISupportInitialize)dgvCreditos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo, lblTipo, lblMonto, lblPlazo, lblInfo;
        private DataGridView dgvCreditos;
        private ComboBox cmbTipo, cmbPlazo;
        private TextBox txtMonto, txtInfoAdicional;
        private Button btnSolicitar;
    }
}
