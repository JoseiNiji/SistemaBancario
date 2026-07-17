namespace CapaEntidad.Excepciones
{
    /// <summary>
    /// Excepción base para todos los errores del sistema bancario.
    /// </summary>
    public class SistemaBancarioException : Exception
    {
        public SistemaBancarioException(string mensaje) : base(mensaje) { }
        public SistemaBancarioException(string mensaje, Exception inner) : base(mensaje, inner) { }
    }

    public class ClienteNoEncontradoException : SistemaBancarioException
    {
        public ClienteNoEncontradoException(string id)
            : base($"El cliente con identificación '{id}' no fue encontrado.") { }
    }

    public class ClienteYaExisteException : SistemaBancarioException
    {
        public ClienteYaExisteException(string id)
            : base($"Ya existe un cliente con la identificación '{id}'.") { }
    }

    public class CuentaNoEncontradaException : SistemaBancarioException
    {
        public CuentaNoEncontradaException(string numero)
            : base($"La cuenta '{numero}' no fue encontrada.") { }
    }

    public class SaldoInsuficienteException : SistemaBancarioException
    {
        public SaldoInsuficienteException(decimal saldo, decimal monto)
            : base($"Saldo insuficiente. Disponible: {saldo:C2} | Requerido: {monto:C2}") { }
    }

    public class CuentaBloqueadaException : SistemaBancarioException
    {
        public CuentaBloqueadaException(string numero)
            : base($"La cuenta '{numero}' se encuentra bloqueada.") { }
    }

    public class IdentificacionInvalidaException : SistemaBancarioException
    {
        public IdentificacionInvalidaException(string id)
            : base($"La identificación '{id}' no tiene un formato válido (cédula o RUC ecuatoriano).") { }
    }

    public class CorreoInvalidoException : SistemaBancarioException
    {
        public CorreoInvalidoException(string correo)
            : base($"El correo '{correo}' no tiene un formato válido.") { }
    }

    public class ArchivoCorruptoException : SistemaBancarioException
    {
        public ArchivoCorruptoException(string ruta, Exception inner)
            : base($"El archivo '{ruta}' está corrupto o tiene formato inválido.", inner) { }
    }

    public class PasswordInvalidaException : SistemaBancarioException
    {
        public PasswordInvalidaException() : base("La contraseña es incorrecta.") { }
    }

    public class UsuarioNoEncontradoException : SistemaBancarioException
    {
        public UsuarioNoEncontradoException(string usuario)
            : base($"El usuario '{usuario}' no fue encontrado.") { }
    }

    public class UsuarioYaExisteException : SistemaBancarioException
    {
        public UsuarioYaExisteException(string usuario)
            : base($"El usuario '{usuario}' ya existe en el sistema.") { }
    }

    public class PermisoInsuficienteException : SistemaBancarioException
    {
        public PermisoInsuficienteException()
            : base("No tiene permisos para realizar esta operación.") { }
    }

    public class MontoInvalidoException : SistemaBancarioException
    {
        public MontoInvalidoException()
            : base("El monto debe ser mayor a cero.") { }
    }
}
