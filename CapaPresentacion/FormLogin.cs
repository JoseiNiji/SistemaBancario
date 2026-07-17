using CapaEntidad.Excepciones;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario de inicio de sesión del sistema bancario AndesBank.
    /// Permite a los usuarios autenticarse con usuario y contraseña.
    /// </summary>
    public partial class FormLogin : Form
    {
        /// <summary>
        /// Servicio de clientes para validar credenciales de acceso.
        /// </summary>
        private readonly ClienteServicio _clienteSvc = FabricaServicios.ObtenerClienteServicio();

        /// <summary>
        /// Contador de intentos fallidos de inicio de sesión (máximo 3).
        /// </summary>
        private int _intentosFallidos = 0;
        private const int MaxIntentos = 3;

        public FormLogin() => InitializeComponent();

        /// <summary>
        /// Maneja el clic en "Ingresar al Sistema".
        /// Valida las credenciales ingresadas y redirige al panel principal.
        /// </summary>
        private async void btnIngresar_Click(object sender, EventArgs e)
        {
            string username = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MostrarError("Ingrese su nombre de usuario y contraseña.");
                return;
            }

            try
            {
                var cliente = await _clienteSvc.LoginAsync(username, password);
                _intentosFallidos = 0;
                SesionActual.IniciarSesion(cliente);

                var dashboard = new FormDashboard();
                dashboard.Show();
                this.Hide();
            }
            catch (UsuarioNoEncontradoException)
            {
                ManejarIntentoFallido();
            }
            catch (PasswordInvalidaException)
            {
                ManejarIntentoFallido();
            }
            catch (Exception ex)
            {
                await FabricaServicios.ObtenerLog().RegistrarErrorAsync(ex);
                MostrarError("Error inesperado al iniciar sesión.");
            }
        }

        /// <summary>
        /// Abre el formulario de registro para nuevos clientes.
        /// </summary>
        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            var form = new FormRegistroCliente();
            form.ShowDialog(this);
        }

        /// <summary>
        /// Maneja un intento de inicio de sesión fallido.
        /// Bloquea el botón al alcanzar 3 intentos fallidos.
        /// </summary>
        private void ManejarIntentoFallido()
        {
            _intentosFallidos++;
            int restantes = MaxIntentos - _intentosFallidos;
            if (restantes <= 0)
            {
                btnIngresar.Enabled = false;
                MostrarError($"Ha superado el máximo de {MaxIntentos} intentos. La aplicación se cerrará.");
                _ = Task.Delay(2000).ContinueWith(_ => Application.Exit());
            }
            else
            {
                MostrarError($"Credenciales incorrectas. Le quedan {restantes} intento(s).");
            }
        }

        /// <summary>
        /// Muestra un mensaje de error en una ventana emergente.
        /// </summary>
        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
