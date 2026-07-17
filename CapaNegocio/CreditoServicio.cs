using CapaDatos;
using CapaEntidad;
using CapaEntidad.Excepciones;
using CapaEntidad.Interfaces;

namespace CapaNegocio
{
    /// Servicio de negocio para la gestión de créditos.
    /// Permite solicitar, aprobar y rechazar créditos de diferentes tipos.
    public class CreditoServicio
    {
        private readonly CreditoRepositorio _repo;
        private readonly ClienteRepositorio _repoCliente;
        private readonly ILog _log;

        public CreditoServicio(CreditoRepositorio repo, ClienteRepositorio repoCliente, ILog log)
        {
            _repo = repo;
            _repoCliente = repoCliente;
            _log = log;
        }

        /// Crea una nueva solicitud de crédito (Personal, Hipotecario o Empresarial)
        /// y la registra en estado Pendiente.
        public async Task<Credito> SolicitarCreditoAsync(string idCliente, string tipoCredito,
                                                          decimal monto, int plazoMeses,
                                                          string infoAdicional = "")
        {
            if (!await _repoCliente.ExisteAsync(idCliente))
                throw new ClienteNoEncontradoException(idCliente);
            if (monto <= 0) throw new MontoInvalidoException();
            if (plazoMeses <= 0)
                throw new SistemaBancarioException("El plazo debe ser mayor a cero meses.");

            Credito credito = tipoCredito.ToLower() switch
            {
                "personal" => new CreditoPersonal { IdentificacionCliente = idCliente },
                "hipotecario" => new CreditoHipotecario
                    { IdentificacionCliente = idCliente, DireccionInmueble = infoAdicional },
                "empresarial" => new CreditoEmpresarial
                    { IdentificacionCliente = idCliente, RazonSocial = infoAdicional },
                _ => throw new ArgumentException($"Tipo de crédito '{tipoCredito}' no válido.")
            };

            credito.MontoSolicitado = monto;
            credito.PlazoMeses = plazoMeses;
            credito.FechaSolicitud = DateTime.Now;
            credito.Estado = EstadoCredito.Pendiente;

            await _repo.AgregarAsync(credito);
            await _log.RegistrarOperacionAsync("SolicitarCredito", idCliente,
                $"Tipo={tipoCredito} | Monto={monto:C2} | Plazo={plazoMeses} meses");
            return credito;
        }

        /// Aprueba un crédito pendiente (solo administradores).
        
        public async Task AprobarCreditoAsync(string idCredito, string idAdministrador)
        {
            await ValidarAdminAsync(idAdministrador);
            var credito = await ObtenerPorIdAsync(idCredito);
            if (credito.Estado != EstadoCredito.Pendiente)
                throw new SistemaBancarioException("Solo se pueden aprobar créditos en estado Pendiente.");

            credito.Estado = EstadoCredito.Aprobado;
            credito.FechaAprobacion = DateTime.Now;
            await _repo.ActualizarAsync(credito);
            await _log.RegistrarOperacionAsync("AprobarCredito", idAdministrador,
                $"CreditoId={idCredito}");
        }
        /// Rechaza un crédito pendiente (solo administradores).
        public async Task RechazarCreditoAsync(string idCredito, string idAdministrador)
        {
            await ValidarAdminAsync(idAdministrador);
            var credito = await ObtenerPorIdAsync(idCredito);
            credito.Estado = EstadoCredito.Rechazado;
            await _repo.ActualizarAsync(credito);
            await _log.RegistrarOperacionAsync("RechazarCredito", idAdministrador,
                $"CreditoId={idCredito}");
        }

        public async Task<List<Credito>> ObtenerTodosAsync() => await _repo.ObtenerTodosAsync();
        public async Task<List<Credito>> ObtenerPorClienteAsync(string id) => await _repo.ObtenerPorClienteAsync(id);

        /// <summary>
        /// Obtiene todos los créditos en estado Pendiente.
        /// </summary>
        public async Task<List<Credito>> ObtenerPendientesAsync()
        {
            var todos = await _repo.ObtenerTodosAsync();
            return todos.Where(c => c.Estado == EstadoCredito.Pendiente).ToList();
        }

        /// <summary>
        /// Busca un crédito por su ID único.
        /// </summary>
        private async Task<Credito> ObtenerPorIdAsync(string id)
        {
            var todos = await _repo.ObtenerTodosAsync();
            return todos.FirstOrDefault(c => c.Id == id)
                   ?? throw new SistemaBancarioException($"Crédito '{id}' no encontrado.");
        }

        /// <summary>
        /// Verifica que el usuario que ejecuta la acción tenga rol de Administrador.
        /// </summary>
        private async Task ValidarAdminAsync(string idAdmin)
        {
            var cliente = await _repoCliente.ObtenerPorIdAsync(idAdmin);
            if (cliente?.Rol != Rol.Administrador)
                throw new PermisoInsuficienteException();
        }
    }
}
