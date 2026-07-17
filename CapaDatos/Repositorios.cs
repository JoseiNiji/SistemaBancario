using CapaEntidad;
using CapaEntidad.Excepciones;

namespace CapaDatos
{
    /// <summary>
    /// Define las rutas de los archivos JSON utilizados para la persistencia.
    /// </summary>
    public static class RutasArchivos
    {
        private static readonly string _base = ObtenerBase();

        private static string ObtenerBase()
        {
            string ruta = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Archivos"));
            Directory.CreateDirectory(ruta);
            return ruta;
        }

        public static string Clientes => Path.Combine(_base, "clientes.json");
        public static string Cuentas => Path.Combine(_base, "cuentas.json");
        public static string Transacciones => Path.Combine(_base, "transacciones.json");
        public static string Creditos => Path.Combine(_base, "creditos.json");
        public static string Usuarios => Path.Combine(_base, "usuarios.json");
    }

    /// <summary>
    /// Repositorio de clientes con operaciones CRUD asíncronas sobre JSON.
    /// </summary>
    public class ClienteRepositorio
    {
        public virtual async Task<List<Cliente>> ObtenerTodosAsync() =>
            await ManejadorJson.LeerAsync<Cliente>(RutasArchivos.Clientes);

        public virtual async Task<Cliente?> ObtenerPorIdAsync(string id)
        {
            var lista = await ObtenerTodosAsync();
            return lista.FirstOrDefault(c =>
                c.Identificacion.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        public async Task GuardarAsync(List<Cliente> clientes) =>
            await ManejadorJson.EscribirAsync(RutasArchivos.Clientes, clientes);

        public virtual async Task AgregarAsync(Cliente cliente)
        {
            var lista = await ObtenerTodosAsync();
            lista.Add(cliente);
            await GuardarAsync(lista);
        }

        public async Task ActualizarAsync(Cliente clienteModificado)
        {
            var lista = await ObtenerTodosAsync();
            int idx = lista.FindIndex(c => c.Identificacion == clienteModificado.Identificacion);
            if (idx < 0) throw new ClienteNoEncontradoException(clienteModificado.Identificacion);
            lista[idx] = clienteModificado;
            await GuardarAsync(lista);
        }

        public async Task EliminarAsync(string id)
        {
            var lista = await ObtenerTodosAsync();
            int removidos = lista.RemoveAll(c => c.Identificacion == id);
            if (removidos == 0) throw new ClienteNoEncontradoException(id);
            await GuardarAsync(lista);
        }

        public virtual async Task<bool> ExisteAsync(string id)
        {
            var lista = await ObtenerTodosAsync();
            return lista.Any(c => c.Identificacion == id);
        }
    }

    /// <summary>
    /// Repositorio de cuentas bancarias con operaciones CRUD asíncronas sobre JSON.
    /// </summary>
    public class CuentaRepositorio
    {
        public virtual async Task<List<CuentaBancaria>> ObtenerTodasAsync() =>
            await ManejadorJson.LeerAsync<CuentaBancaria>(RutasArchivos.Cuentas);

        public virtual async Task<CuentaBancaria?> ObtenerPorNumeroAsync(string numero)
        {
            var lista = await ObtenerTodasAsync();
            return lista.FirstOrDefault(c =>
                c.NumeroCuenta.Equals(numero, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<List<CuentaBancaria>> ObtenerPorClienteAsync(string idCliente)
        {
            var lista = await ObtenerTodasAsync();
            return lista.Where(c => c.IdentificacionCliente == idCliente).ToList();
        }

        public async Task GuardarAsync(List<CuentaBancaria> cuentas) =>
            await ManejadorJson.EscribirAsync(RutasArchivos.Cuentas, cuentas);

        public virtual async Task AgregarAsync(CuentaBancaria cuenta)
        {
            var lista = await ObtenerTodasAsync();
            lista.Add(cuenta);
            await GuardarAsync(lista);
        }

        public virtual async Task ActualizarAsync(CuentaBancaria cuentaModificada)
        {
            var lista = await ObtenerTodasAsync();
            int idx = lista.FindIndex(c => c.NumeroCuenta == cuentaModificada.NumeroCuenta);
            if (idx < 0) throw new CuentaNoEncontradaException(cuentaModificada.NumeroCuenta);
            lista[idx] = cuentaModificada;
            await GuardarAsync(lista);
        }
    }

    /// <summary>
    /// Repositorio de transacciones bancarias con operaciones asíncronas sobre JSON.
    /// </summary>
    public class TransaccionRepositorio
    {
        public async Task<List<Transaccion>> ObtenerTodasAsync() =>
            await ManejadorJson.LeerAsync<Transaccion>(RutasArchivos.Transacciones);

        public async Task<List<Transaccion>> ObtenerPorCuentaAsync(string numeroCuenta)
        {
            var lista = await ObtenerTodasAsync();
            return lista.Where(t => t.NumeroCuenta == numeroCuenta ||
                (t is Transferencia tr && tr.NumeroCuentaDestino == numeroCuenta)).ToList();
        }

        public virtual async Task RegistrarAsync(Transaccion transaccion)
        {
            var lista = await ObtenerTodasAsync();
            lista.Add(transaccion);
            await ManejadorJson.EscribirAsync(RutasArchivos.Transacciones, lista);
        }
    }

    /// <summary>
    /// Repositorio de créditos con operaciones CRUD asíncronas sobre JSON.
    /// </summary>
    public class CreditoRepositorio
    {
        public async Task<List<Credito>> ObtenerTodosAsync() =>
            await ManejadorJson.LeerAsync<Credito>(RutasArchivos.Creditos);

        public async Task<List<Credito>> ObtenerPorClienteAsync(string idCliente)
        {
            var lista = await ObtenerTodosAsync();
            return lista.Where(c => c.IdentificacionCliente == idCliente).ToList();
        }

        public async Task GuardarAsync(List<Credito> creditos) =>
            await ManejadorJson.EscribirAsync(RutasArchivos.Creditos, creditos);

        public async Task AgregarAsync(Credito credito)
        {
            var lista = await ObtenerTodosAsync();
            lista.Add(credito);
            await GuardarAsync(lista);
        }

        public async Task ActualizarAsync(Credito creditoModificado)
        {
            var lista = await ObtenerTodosAsync();
            int idx = lista.FindIndex(c => c.Id == creditoModificado.Id);
            if (idx >= 0) lista[idx] = creditoModificado;
            await GuardarAsync(lista);
        }
    }

    /// <summary>
    /// Repositorio de usuarios (credenciales) con operaciones asíncronas sobre JSON.
    /// </summary>
    public class UsuarioRepositorio
    {
        public async Task<List<Usuario>> ObtenerTodosAsync() =>
            await ManejadorJson.LeerAsync<Usuario>(RutasArchivos.Usuarios);

        public async Task<Usuario?> ObtenerPorUsernameAsync(string username)
        {
            var lista = await ObtenerTodosAsync();
            return lista.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<Usuario?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            var lista = await ObtenerTodosAsync();
            return lista.FirstOrDefault(u =>
                u.Identificacion.Equals(identificacion, StringComparison.OrdinalIgnoreCase));
        }

        public async Task GuardarAsync(List<Usuario> usuarios) =>
            await ManejadorJson.EscribirAsync(RutasArchivos.Usuarios, usuarios);

        public async Task AgregarAsync(Usuario usuario)
        {
            var lista = await ObtenerTodosAsync();
            lista.Add(usuario);
            await GuardarAsync(lista);
        }

        public async Task<bool> ExisteUsernameAsync(string username)
        {
            var lista = await ObtenerTodosAsync();
            return lista.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> EsPrimerUsuarioAsync()
        {
            var lista = await ObtenerTodosAsync();
            return !lista.Any();
        }

        public async Task EliminarAsync(string username)
        {
            var lista = await ObtenerTodosAsync();
            int removidos = lista.RemoveAll(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (removidos == 0) throw new UsuarioNoEncontradoException(username);
            await GuardarAsync(lista);
        }
    }
}
