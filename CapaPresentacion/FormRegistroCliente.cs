using CapaEntidad;
using CapaEntidad.Excepciones;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de registro de nuevos clientes en el sistema.
    /// Valida campos obligatorios, formato de cédula, correo y coincidencia de contraseñas.
    /// El primer usuario registrado obtiene automáticamente el rol de Administrador.
    /// </summary>
    public partial class FormRegistroCliente : Form
    {
        private readonly ClienteServicio _svc = FabricaServicios.ObtenerClienteServicio();

        public FormRegistroCliente() => InitializeComponent();

        /// <summary>
        /// Valida los campos y registra al nuevo cliente.
        /// Maneja excepciones específicas para mostrar mensajes claros al usuario.
        /// </summary>
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            try
            {
                var cliente = await _svc.RegistrarClienteAsync(
                    txtId.Text.Trim(),
                    txtNombre.Text.Trim(),
                    txtApellido.Text.Trim(),
                    txtCorreo.Text.Trim(),
                    txtTelefono.Text.Trim(),
                    txtDireccion.Text.Trim(),
                    txtUsuario.Text.Trim(),
                    txtPassword.Text);

                string mensaje = cliente.Rol == Rol.Administrador
                    ? $"Cliente '{cliente.NombreCompleto}' registrado exitosamente.\n(Administrador — primer registro del sistema)"
                    : $"Cliente '{cliente.NombreCompleto}' registrado exitosamente.";
                MessageBox.Show(mensaje, "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (IdentificacionInvalidaException ex)
            {
                MostrarError(ex.Message);
            }
            catch (CorreoInvalidoException ex)
            {
                MostrarError(ex.Message);
            }
            catch (ClienteYaExisteException ex)
            {
                MostrarError(ex.Message);
            }
            catch (UsuarioYaExisteException ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                await FabricaServicios.ObtenerLog().RegistrarErrorAsync(ex);
                MostrarError("Error inesperado al registrar el cliente.");
            }
        }

        /// <summary>
        /// Valida que los campos obligatorios tengan contenido y que las contraseñas coincidan.
        /// </summary>
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MostrarError("Todos los campos marcados con * son obligatorios.");
                return false;
            }
            if (txtPassword.Text != txtConfirmarPassword.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Cierra el formulario de registro sin guardar.
        /// </summary>
        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();

        /// <summary>
        /// Muestra un mensaje de error de validación.
        /// </summary>
        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
