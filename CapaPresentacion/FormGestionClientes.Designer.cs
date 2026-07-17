namespace CapaPresentacion
{
    partial class FormGestionClientes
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
            lblTitulo    = new Label();
            dgvClientes  = new DataGridView();
            lblIdEdicion = new Label();
            lblNombre    = new Label(); txtNombre    = new TextBox();
            lblApellido  = new Label(); txtApellido  = new TextBox();
            lblCorreo    = new Label(); txtCorreo    = new TextBox();
            lblTelefono  = new Label(); txtTelefono  = new TextBox();
            lblDireccion = new Label(); txtDireccion = new TextBox();
            btnEditar    = new Button(); btnGuardar = new Button(); btnEliminar = new Button();
            btnAgregarCliente = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();

            ClientSize = new Size(750, 560);
            Text = "Gestión de Clientes (Administrador)";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FondoFormulario;
            Font = Tema.FuenteTexto(9F);

            lblTitulo.Text = "Gestión de Clientes (Administrador)";
            lblTitulo.Font = Tema.FuenteTitulo(13F);
            lblTitulo.ForeColor = Tema.VerdeOscuro;
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Size = new Size(730, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            dgvClientes.Location = new Point(10, 50);
            dgvClientes.Size = new Size(730, 200);
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.CellDoubleClick += dgvClientes_CellDoubleClick;
            Tema.EstilizarGrid(dgvClientes);

            lblIdEdicion.Text = "Seleccione un cliente para editar";
            lblIdEdicion.ForeColor = Tema.TextoTenue;
            lblIdEdicion.Font = Tema.FuenteSubtitulo(9F);
            lblIdEdicion.Location = new Point(10, 260);
            lblIdEdicion.Size = new Size(400, 20);

            int y = 285, gap = 44;

            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(10, y);
            lblNombre.Size = new Size(100, 20);
            lblNombre.Font = Tema.FuenteTexto(9F);
            lblNombre.ForeColor = Tema.TextoOscuro;
            txtNombre.Location = new Point(115, y - 3);
            txtNombre.Size = new Size(620, 26);
            txtNombre.Font = Tema.FuenteTexto(9F);
            y += gap;

            lblApellido.Text = "Apellido:";
            lblApellido.Location = new Point(10, y);
            lblApellido.Size = new Size(100, 20);
            lblApellido.Font = Tema.FuenteTexto(9F);
            lblApellido.ForeColor = Tema.TextoOscuro;
            txtApellido.Location = new Point(115, y - 3);
            txtApellido.Size = new Size(620, 26);
            txtApellido.Font = Tema.FuenteTexto(9F);
            y += gap;

            lblCorreo.Text = "Correo:";
            lblCorreo.Location = new Point(10, y);
            lblCorreo.Size = new Size(100, 20);
            lblCorreo.Font = Tema.FuenteTexto(9F);
            lblCorreo.ForeColor = Tema.TextoOscuro;
            txtCorreo.Location = new Point(115, y - 3);
            txtCorreo.Size = new Size(620, 26);
            txtCorreo.Font = Tema.FuenteTexto(9F);
            y += gap;

            lblTelefono.Text = "Teléfono:";
            lblTelefono.Location = new Point(10, y);
            lblTelefono.Size = new Size(100, 20);
            lblTelefono.Font = Tema.FuenteTexto(9F);
            lblTelefono.ForeColor = Tema.TextoOscuro;
            txtTelefono.Location = new Point(115, y - 3);
            txtTelefono.Size = new Size(620, 26);
            txtTelefono.Font = Tema.FuenteTexto(9F);
            y += gap;

            lblDireccion.Text = "Dirección:";
            lblDireccion.Location = new Point(10, y);
            lblDireccion.Size = new Size(100, 20);
            lblDireccion.Font = Tema.FuenteTexto(9F);
            lblDireccion.ForeColor = Tema.TextoOscuro;
            txtDireccion.Location = new Point(115, y - 3);
            txtDireccion.Size = new Size(620, 26);
            txtDireccion.Font = Tema.FuenteTexto(9F);
            y += gap;

            btnEditar.Text = "Cargar para Editar";
            btnEditar.Location = new Point(10, y);
            btnEditar.Size = new Size(180, 36);
            Tema.EstilizarBoton(btnEditar, Tema.Azul, 9F);
            btnEditar.Click += btnEditar_Click;

            btnGuardar.Text = "Guardar Cambios";
            btnGuardar.Location = new Point(205, y);
            btnGuardar.Size = new Size(160, 36);
            Tema.EstilizarBoton(btnGuardar, Tema.VerdeMedio, 9F);
            btnGuardar.Click += btnGuardar_Click;

            btnEliminar.Text = "Eliminar Cliente";
            btnEliminar.Location = new Point(380, y);
            btnEliminar.Size = new Size(160, 36);
            Tema.EstilizarBoton(btnEliminar, Tema.Rojo, 9F);
            btnEliminar.Click += btnEliminar_Click;

            btnAgregarCliente.Text = "+ Agregar Cliente";
            btnAgregarCliente.Location = new Point(555, y);
            btnAgregarCliente.Size = new Size(180, 36);
            Tema.EstilizarBoton(btnAgregarCliente, Tema.VerdeClaro, 9F);
            btnAgregarCliente.Click += btnAgregarCliente_Click;

            Controls.AddRange(new Control[]{
                lblTitulo, dgvClientes, lblIdEdicion,
                lblNombre, txtNombre, lblApellido, txtApellido, lblCorreo, txtCorreo,
                lblTelefono, txtTelefono, lblDireccion, txtDireccion,
                btnEditar, btnGuardar, btnEliminar, btnAgregarCliente
            });
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo, lblIdEdicion, lblNombre, lblApellido, lblCorreo, lblTelefono, lblDireccion;
        private DataGridView dgvClientes;
        private TextBox txtNombre, txtApellido, txtCorreo, txtTelefono, txtDireccion;
        private Button btnEditar, btnGuardar, btnEliminar, btnAgregarCliente;
    }
}
