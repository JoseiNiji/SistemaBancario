using CapaDatos;
using CapaEntidad;
using CapaEntidad.Excepciones;
using CapaEntidad.Interfaces;
using Utilidades;

namespace CapaNegocio
{
    /// Servicio de negocio para la gestión de clientes y usuarios.
    /// Implementa registro, autenticación, modificación y eliminación de clientes.
    public class ClienteServicio
    {
        private readonly ClienteRepositorio _repo;
        private readonly UsuarioRepositorio _repoUsuario;
        private readonly ILog _log;

        public ClienteServicio(ClienteRepositorio repo, UsuarioRepositorio repoUsuario, ILog log)
        {
            _repo = repo;
            _repoUsuario = repoUsuario;
            _log = log;
        }

        /// Registra un nuevo cliente con sus credenciales de acceso.
        /// El primer usuario del sistema obtiene automáticamente el rol Administrador.
        public async Task<Cliente> RegistrarClienteAsync(
            string identificacion, string nombre, string apellido,
            string correo, string telefono, string direccion,
            string username, string password)
        {
            Validador.ValidarCedula(identificacion);
            Validador.ValidarCorreo(correo);

            if (string.IsNullOrWhiteSpace(username))
                throw new SistemaBancarioException("El nombre de usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
                throw new SistemaBancarioException("La contraseña debe tener al menos 4 caracteres.");

            if (await _repo.ExisteAsync(identificacion))
                throw new ClienteYaExisteException(identificacion);

            if (await _repoUsuario.ExisteUsernameAsync(username))
                throw new UsuarioYaExisteException(username);

            bool esPrimero = await _repoUsuario.EsPrimerUsuarioAsync();
            Rol rol = esPrimero ? Rol.Administrador : Rol.Cliente;

            var cliente = new Cliente
            {
                Identificacion = identificacion,
                Nombre = nombre.Trim(),
                Apellido = apellido.Trim(),
                Correo = correo.Trim().ToLower(),
                Telefono = telefono.Trim(),
                Direccion = direccion.Trim(),
                FechaRegistro = DateTime.Now,
                Rol = rol
            };

            var usuario = new Usuario
            {
                Username = username.Trim().ToLower(),
                PasswordHash = Validador.HashPassword(password),
                Identificacion = identificacion,
                Rol = rol
            };

            await _repo.AgregarAsync(cliente);
            await _repoUsuario.AgregarAsync(usuario);
            await _log.RegistrarOperacionAsync("RegistrarCliente", username,
                $"Rol asignado: {rol}");

            return cliente;
        }

        /// Autentica un usuario por username y contraseña (hash SHA256).
        /// Retorna el cliente asociado si las credenciales son válidas.
        public async Task<Cliente> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new SistemaBancarioException("Ingrese usuario y contraseña.");

            var usuario = await _repoUsuario.ObtenerPorUsernameAsync(username)
                          ?? throw new UsuarioNoEncontradoException(username);

            string hash = Validador.HashPassword(password);
            if (usuario.PasswordHash != hash)
                throw new PasswordInvalidaException();

            var cliente = await _repo.ObtenerPorIdAsync(usuario.Identificacion)
                          ?? throw new ClienteNoEncontradoException(usuario.Identificacion);

            await _log.RegistrarOperacionAsync("Login", username, "Inicio de sesión exitoso");
            return cliente;
        }

        /// Modifica los datos personales de un cliente existente.
        public async Task ModificarClienteAsync(string identificacion, string nombre, string apellido,
                                                 string correo, string telefono, string direccion)
        {
            Validador.ValidarCorreo(correo);
            var cliente = await _repo.ObtenerPorIdAsync(identificacion)
                          ?? throw new ClienteNoEncontradoException(identificacion);

            cliente.Nombre = nombre.Trim();
            cliente.Apellido = apellido.Trim();
            cliente.Correo = correo.Trim().ToLower();
            cliente.Telefono = telefono.Trim();
            cliente.Direccion = direccion.Trim();

            await _repo.ActualizarAsync(cliente);
            await _log.RegistrarOperacionAsync("ModificarCliente", identificacion, "Datos actualizados");
        }

        /// Elimina un cliente y su usuario asociado del sistema.
        public async Task EliminarClienteAsync(string identificacion)
        {
            var usuario = await _repoUsuario.ObtenerPorIdentificacionAsync(identificacion);
            await _repo.EliminarAsync(identificacion);
            if (usuario != null)
                await _repoUsuario.EliminarAsync(usuario.Username);
            await _log.RegistrarOperacionAsync("EliminarCliente", identificacion, "Cliente y usuario eliminados");
        }

        /// Obtiene un cliente por su identificación.
        public async Task<Cliente> ObtenerPorIdAsync(string id) =>
            await _repo.ObtenerPorIdAsync(id) ?? throw new ClienteNoEncontradoException(id);

        /// Obtiene todos los clientes registrados.
        public async Task<List<Cliente>> ObtenerTodosAsync() => await _repo.ObtenerTodosAsync();

        /// Verifica si un cliente tiene rol de administrador.
        public async Task<bool> EsAdministradorAsync(string id)
        {
            var c = await _repo.ObtenerPorIdAsync(id);
            return c?.Rol == Rol.Administrador;
        }
    }
}
