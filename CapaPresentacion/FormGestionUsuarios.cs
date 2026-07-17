using CapaEntidad.Excepciones;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de administración de usuarios del sistema.
    /// Permite ver todos los usuarios registrados y eliminar usuarios no deseados.
    /// </summary>
    public partial class FormGestionUsuarios : Form
    {
        private readonly ClienteServicio _svc = FabricaServicios.ObtenerClienteServicio();

        public FormGestionUsuarios() => InitializeComponent();

        /// <summary>
        /// Al cargar, obtiene la lista completa de usuarios del sistema.
        /// </summary>
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await CargarUsuariosAsync();
        }

        /// <summary>
        /// Carga los usuarios en el DataGridView con formato de tabla.
        /// </summary>
        private async Task CargarUsuariosAsync()
        {
            var clientes = await _svc.ObtenerTodosAsync();
            dgvUsuarios.DataSource = clientes.Select(c => new
            {
                c.Identificacion,
                c.Nombre,
                c.Apellido,
                Rol = c.Rol.ToString(),
                Registro = c.FechaRegistro.ToString("dd/MM/yyyy")
            }).ToList();
        }

        /// <summary>
        /// Elimina el usuario seleccionado tras confirmación del administrador.
        /// </summary>
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
            { MostrarError("Seleccione un usuario de la lista."); return; }

            string id = dgvUsuarios.SelectedRows[0].Cells["Identificacion"].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(id)) return;

            if (MessageBox.Show($"Eliminar usuario con ID '{id}'?\nSe borrarán todos sus datos y cuentas asociadas.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _svc.EliminarClienteAsync(id);
                MessageBox.Show("Usuario eliminado correctamente.", "Exito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarUsuariosAsync();
            }
            catch (Exception ex)
            {
                await FabricaServicios.ObtenerLog().RegistrarErrorAsync(ex);
                MostrarError(ex.Message);
            }
        }

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
