using CapaEntidad.Excepciones;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de administración de clientes (solo para Administradores).
    /// Permite ver, editar, eliminar y agregar clientes desde una interfaz con DataGridView.
    /// </summary>
    public partial class FormGestionClientes : Form
    {
        private readonly ClienteServicio _svc = FabricaServicios.ObtenerClienteServicio();

        public FormGestionClientes() => InitializeComponent();

        /// <summary>
        /// Al cargar el formulario, se obtiene la lista completa de clientes.
        /// </summary>
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await CargarClientesAsync();
        }

        /// <summary>
        /// Carga todos los clientes en el DataGridView con formato legible.
        /// </summary>
        private async Task CargarClientesAsync()
        {
            var clientes = await _svc.ObtenerTodosAsync();
            dgvClientes.DataSource = clientes.Select(c => new
            {
                Identificacion = c.Identificacion,
                c.Nombre,
                c.Apellido,
                c.Correo,
                c.Telefono,
                Rol = c.Rol.ToString(),
                Registro = c.FechaRegistro.ToString("dd/MM/yyyy")
            }).ToList();
        }

        /// <summary>
        /// Carga los datos del cliente seleccionado en los campos de edición.
        /// Se activa con el botón "Cargar para Editar" o al hacer doble clic en una fila.
        /// </summary>
        private async void CargarDatosClienteSeleccionado()
        {
            if (!ObtenerIdSeleccionado(out string id)) return;
            try
            {
                var cliente = await _svc.ObtenerPorIdAsync(id);
                txtNombre.Text = cliente.Nombre;
                txtApellido.Text = cliente.Apellido;
                txtCorreo.Text = cliente.Correo;
                txtTelefono.Text = cliente.Telefono;
                txtDireccion.Text = cliente.Direccion;
                lblIdEdicion.Text = $"Editando: {id}";
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Maneja el clic en "Cargar para Editar".
        /// </summary>
        private void btnEditar_Click(object sender, EventArgs e)
        {
            CargarDatosClienteSeleccionado();
        }

        /// <summary>
        /// Maneja el doble clic en el DataGridView para cargar los datos del cliente.
        /// </summary>
        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarDatosClienteSeleccionado();
        }

        /// <summary>
        /// Guarda los cambios realizados en los campos de edición del cliente.
        /// </summary>
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            string id = lblIdEdicion.Tag?.ToString() ?? "";
            if (string.IsNullOrEmpty(id)) { MostrarError("Seleccione un cliente para editar."); return; }
            try
            {
                await _svc.ModificarClienteAsync(id, txtNombre.Text, txtApellido.Text,
                    txtCorreo.Text, txtTelefono.Text, txtDireccion.Text);
                MessageBox.Show("Cliente actualizado correctamente.", "Exito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarClientesAsync();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Elimina el cliente seleccionado tras confirmación del usuario.
        /// </summary>
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!ObtenerIdSeleccionado(out string id)) return;
            if (MessageBox.Show($"Eliminar al cliente {id}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _svc.EliminarClienteAsync(id);
                MessageBox.Show("Cliente eliminado.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarClientesAsync();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        /// <summary>
        /// Abre el formulario de registro para que el administrador agregue un nuevo cliente.
        /// </summary>
        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            var form = new FormRegistroCliente();
            form.ShowDialog(this);
        }

        /// <summary>
        /// Obtiene el ID del cliente seleccionado en el DataGridView y lo almacena en Tag.
        /// </summary>
        private bool ObtenerIdSeleccionado(out string id)
        {
            id = "";
            if (dgvClientes.SelectedRows.Count == 0)
            { MostrarError("Seleccione un cliente de la lista."); return false; }
            id = dgvClientes.SelectedRows[0].Cells["Identificacion"].Value?.ToString() ?? "";
            lblIdEdicion.Tag = id;
            return true;
        }

        /// <summary>
        /// Muestra un mensaje de error en una ventana emergente.
        /// </summary>
        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
