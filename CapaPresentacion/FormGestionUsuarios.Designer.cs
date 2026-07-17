namespace CapaPresentacion
{
    partial class FormGestionUsuarios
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
            dgvUsuarios = new DataGridView();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();

            ClientSize = new Size(680, 420);
            Text = "Gestión de Usuarios (Administrador)";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            lblTitulo.Text = "Gestión de Usuarios";
            lblTitulo.Font = Tema.FuenteTitulo(14F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Size = new Size(660, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            dgvUsuarios.Location = new Point(10, 55);
            dgvUsuarios.Size = new Size(660, 250);
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.RowHeadersVisible = false;
            Tema.EstilizarGrid(dgvUsuarios);

            btnEliminar.Text = "Eliminar Usuario";
            btnEliminar.Location = new Point(10, 320);
            btnEliminar.Size = new Size(180, 40);
            Tema.EstilizarBoton(btnEliminar, Tema.Rojo, 10F);
            btnEliminar.Click += btnEliminar_Click;

            Controls.AddRange(new Control[] { lblTitulo, dgvUsuarios, btnEliminar });
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvUsuarios;
        private Button btnEliminar;
    }
}
