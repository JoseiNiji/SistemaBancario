using CapaDatos;
using CapaEntidad;
using CapaEntidad.Excepciones;
using CapaEntidad.Interfaces;
using Utilidades;

namespace CapaNegocio
{
    /// <summary>
    /// Servicio de negocio para la gestión de cuentas bancarias.
    /// Implementa creación, depósitos, retiros, transferencias y bloqueo/desbloqueo.
    /// </summary>
    public class CuentaServicio
    {
        private readonly CuentaRepositorio _repoCuenta;
        private readonly TransaccionRepositorio _repoTx;
        private readonly ClienteRepositorio _repoCliente;
        private readonly ILog _log;

        public CuentaServicio(CuentaRepositorio repoCuenta,
                              TransaccionRepositorio repoTx,
                              ClienteRepositorio repoCliente,
                              ILog log)
        {
            _repoCuenta = repoCuenta;
            _repoTx = repoTx;
            _repoCliente = repoCliente;
            _log = log;
        }

        /// <summary>
        /// Crea una nueva cuenta bancaria (Ahorros, Corriente o Empresarial).
        /// Valida que el cliente exista y no tenga ya una cuenta del mismo tipo.
        /// </summary>
        public async Task<CuentaBancaria> CrearCuentaAsync(string idCliente, string tipoCuenta,
                                                            decimal saldoInicial = 0m)
        {
            if (!await _repoCliente.ExisteAsync(idCliente))
                throw new ClienteNoEncontradoException(idCliente);
            if (saldoInicial < 0)
                throw new MontoInvalidoException();

            var existentes = await _repoCuenta.ObtenerPorClienteAsync(idCliente);
            string tipoNormalizado = tipoCuenta.ToLower();
            if (existentes.Any(c => CoincideTipo(c, tipoNormalizado)))
                throw new ArgumentException($"El cliente ya posee una cuenta de tipo {tipoCuenta}.");

            CuentaBancaria cuenta = tipoNormalizado switch
            {
                "ahorros" => new CuentaAhorros(),
                "corriente" => new CuentaCorriente(),
                "empresarial" => new CuentaEmpresarial(),
                _ => throw new ArgumentException($"Tipo de cuenta '{tipoCuenta}' no válido.")
            };

            cuenta.NumeroCuenta = GeneradorCuenta.GenerarNumeroCuenta();
            cuenta.IdentificacionCliente = idCliente;
            cuenta.Saldo = saldoInicial;
            cuenta.FechaCreacion = DateTime.Now;

            await _repoCuenta.AgregarAsync(cuenta);
            await _log.RegistrarOperacionAsync("CrearCuenta", idCliente,
                $"Tipo={tipoCuenta} | Número={cuenta.NumeroCuenta}");
            return cuenta;
        }

        /// <summary>
        /// Realiza un depósito en la cuenta especificada.
        /// </summary>
        public async Task DepositarAsync(string numeroCuenta, decimal monto, string descripcion = "Depósito")
        {
            if (monto <= 0) throw new MontoInvalidoException();

            var cuenta = await ObtenerCuentaActivaAsync(numeroCuenta);
            cuenta.Saldo += monto;
            await _repoCuenta.ActualizarAsync(cuenta);

            await _repoTx.RegistrarAsync(new Deposito
            {
                NumeroCuenta = numeroCuenta,
                Monto = monto,
                Descripcion = descripcion,
                Fecha = DateTime.Now
            });
            await _log.RegistrarOperacionAsync("Deposito", numeroCuenta, $"Monto={monto:C2}");
        }

        /// <summary>
        /// Realiza un retiro de una cuenta, aplicando la comisión según el tipo de cuenta.
        /// Para cuentas corrientes considera el sobregiro permitido.
        /// </summary>
        public async Task RetirarAsync(string numeroCuenta, decimal monto, string descripcion = "Retiro")
        {
            if (monto <= 0) throw new MontoInvalidoException();

            var cuenta = await ObtenerCuentaActivaAsync(numeroCuenta);
            decimal comision = cuenta.CalcularComision(monto);
            decimal totalDescontar = monto + comision;

            decimal limiteDisponible = cuenta is CuentaCorriente cc
                ? cuenta.Saldo + cc.SobregiroPermitido
                : cuenta.Saldo;

            if (totalDescontar > limiteDisponible)
                throw new SaldoInsuficienteException(cuenta.Saldo, totalDescontar);

            cuenta.Saldo -= totalDescontar;
            await _repoCuenta.ActualizarAsync(cuenta);

            await _repoTx.RegistrarAsync(new Retiro
            {
                NumeroCuenta = numeroCuenta,
                Monto = monto,
                Descripcion = $"{descripcion} (comisión: {comision:C2})",
                Fecha = DateTime.Now
            });
            await _log.RegistrarOperacionAsync("Retiro", numeroCuenta, $"Monto={monto:C2} | Comisión={comision:C2}");
        }

        /// <summary>
        /// Transfiere fondos entre dos cuentas bancarias.
        /// Aplica comisiones, límites de transferencia empresarial y sobregiro.
        /// </summary>
        public async Task TransferirAsync(string cuentaOrigen, string cuentaDestino, decimal monto,
                                           string descripcion = "Transferencia")
        {
            if (monto <= 0) throw new MontoInvalidoException();
            if (cuentaOrigen == cuentaDestino)
                throw new ArgumentException("La cuenta de origen y destino no pueden ser la misma.");

            var origen = await ObtenerCuentaActivaAsync(cuentaOrigen);
            var destino = await ObtenerCuentaActivaAsync(cuentaDestino);

            decimal comision = origen.CalcularComision(monto);
            decimal totalDescontar = monto + comision;

            if (origen is CuentaEmpresarial emp && monto > emp.LimiteTransferencia)
                throw new SistemaBancarioException(
                    $"El monto supera el límite de transferencia empresarial ({emp.LimiteTransferencia:C2}).");

            decimal limiteDisponible = origen is CuentaCorriente cc
                ? origen.Saldo + cc.SobregiroPermitido
                : origen.Saldo;

            if (totalDescontar > limiteDisponible)
                throw new SaldoInsuficienteException(origen.Saldo, totalDescontar);

            origen.Saldo -= totalDescontar;
            destino.Saldo += monto;

            await _repoCuenta.ActualizarAsync(origen);
            await _repoCuenta.ActualizarAsync(destino);

            await _repoTx.RegistrarAsync(new Transferencia
            {
                NumeroCuenta = cuentaOrigen,
                NumeroCuentaDestino = cuentaDestino,
                Monto = monto,
                Descripcion = descripcion,
                Fecha = DateTime.Now
            });
            await _log.RegistrarOperacionAsync("Transferencia", cuentaOrigen,
                $"Destino={cuentaDestino} | Monto={monto:C2}");
        }

        /// <summary>
        /// Cambia el estado de bloqueo de una cuenta.
        /// </summary>
        public async Task CambiarBloqueoAsync(string numeroCuenta, bool bloquear)
        {
            var cuenta = await _repoCuenta.ObtenerPorNumeroAsync(numeroCuenta)
                         ?? throw new CuentaNoEncontradaException(numeroCuenta);
            cuenta.EstaBloqueada = bloquear;
            await _repoCuenta.ActualizarAsync(cuenta);
            await _log.RegistrarOperacionAsync("CambiarBloqueo", numeroCuenta,
                $"Bloqueada={bloquear}");
        }

        public async Task<CuentaBancaria> ObtenerPorNumeroAsync(string numero) =>
            await _repoCuenta.ObtenerPorNumeroAsync(numero)
            ?? throw new CuentaNoEncontradaException(numero);

        public async Task<List<CuentaBancaria>> ObtenerPorClienteAsync(string idCliente) =>
            await _repoCuenta.ObtenerPorClienteAsync(idCliente);

        public async Task<List<CuentaBancaria>> ObtenerTodasAsync() =>
            await _repoCuenta.ObtenerTodasAsync();

        public async Task<List<Transaccion>> ObtenerHistorialAsync(string numeroCuenta) =>
            await _repoTx.ObtenerPorCuentaAsync(numeroCuenta);

        /// <summary>
        /// Verifica si una cuenta existente coincide con el tipo especificado.
        /// </summary>
        private static bool CoincideTipo(CuentaBancaria cuenta, string tipo)
        {
            return tipo switch
            {
                "ahorros" => cuenta is CuentaAhorros,
                "corriente" => cuenta is CuentaCorriente,
                "empresarial" => cuenta is CuentaEmpresarial,
                _ => false
            };
        }

        /// <summary>
        /// Obtiene una cuenta verificando que exista y no esté bloqueada.
        /// </summary>
        private async Task<CuentaBancaria> ObtenerCuentaActivaAsync(string numeroCuenta)
        {
            var cuenta = await _repoCuenta.ObtenerPorNumeroAsync(numeroCuenta)
                         ?? throw new CuentaNoEncontradaException(numeroCuenta);
            if (cuenta.EstaBloqueada) throw new CuentaBloqueadaException(numeroCuenta);
            return cuenta;
        }
    }
}
