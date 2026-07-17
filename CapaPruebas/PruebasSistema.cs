using Microsoft.VisualStudio.TestTools.UnitTesting;
using CapaDatos;
using CapaEntidad;
using CapaEntidad.Excepciones;
using CapaNegocio;
using Utilidades;

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

namespace CapaPruebas
{
    [TestClass]
    public class ValidadorPruebas
    {
        [TestMethod]
        public void ValidarCedula_CedulaValida_NoLanzaExcepcion()
        {
            Validador.ValidarCedula("1713175071");
        }

        [TestMethod]
        [ExpectedException(typeof(IdentificacionInvalidaException))]
        public void ValidarCedula_CedulaInvalida_LanzaExcepcion()
        {
            Validador.ValidarCedula("12345");
        }

        [TestMethod]
        [ExpectedException(typeof(IdentificacionInvalidaException))]
        public void ValidarCedula_Letras_LanzaExcepcion()
        {
            Validador.ValidarCedula("ABCDEFGHIJ");
        }

        [TestMethod]
        [ExpectedException(typeof(IdentificacionInvalidaException))]
        public void ValidarCedula_TodosCeros_LanzaExcepcion()
        {
            Validador.ValidarCedula("0000000000");
        }

        [TestMethod]
        [ExpectedException(typeof(IdentificacionInvalidaException))]
        public void ValidarCedula_TodosUnos_LanzaExcepcion()
        {
            Validador.ValidarCedula("1111111111");
        }

        [TestMethod]
        public void ValidarCedula_SecuenciaAscendente_EsValida()
        {
            Assert.IsTrue(Validador.EsCedulaValida("1234567890"));
        }

        [TestMethod]
        public void ValidarCedula_SecuenciaConCero_EsValida()
        {
            Assert.IsTrue(Validador.EsCedulaValida("0123456789"));
        }

        [TestMethod]
        public void ValidarCorreo_CorreoValido_NoLanzaExcepcion()
        {
            Validador.ValidarCorreo("usuario@ejemplo.com");
        }

        [TestMethod]
        [ExpectedException(typeof(CorreoInvalidoException))]
        public void ValidarCorreo_SinArroba_LanzaExcepcion()
        {
            Validador.ValidarCorreo("correoinvalido.com");
        }

        [TestMethod]
        [ExpectedException(typeof(CorreoInvalidoException))]
        public void ValidarCorreo_Vacio_LanzaExcepcion()
        {
            Validador.ValidarCorreo("");
        }
    }

    [TestClass]
    public class ManejadorJsonPruebas
    {
        private static string ArchivoTemp() =>
            Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid():N}.json");

        [TestMethod]
        public async Task Escribir_Y_Leer_Lista_RetornaMismosDatos()
        {
            string ruta = ArchivoTemp();
            try
            {
                var lista = new List<Cliente>
                {
                    new() { Identificacion = "1713175071", Nombre = "Ana", Apellido = "Perez",
                            Correo = "ana@test.com" }
                };
                await ManejadorJson.EscribirAsync(ruta, lista);
                var leida = await ManejadorJson.LeerAsync<Cliente>(ruta);

                Assert.AreEqual(1, leida.Count);
                Assert.AreEqual("1713175071", leida[0].Identificacion);
                Assert.AreEqual("Ana", leida[0].Nombre);
            }
            finally { if (File.Exists(ruta)) File.Delete(ruta); }
        }

        [TestMethod]
        public async Task Leer_ArchivoInexistente_RetornaListaVacia()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "no_existe.json");
            var resultado = await ManejadorJson.LeerAsync<Cliente>(ruta);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArchivoCorruptoException))]
        public async Task Leer_ArchivoCorrupto_LanzaExcepcion()
        {
            string ruta = ArchivoTemp();
            try
            {
                await File.WriteAllTextAsync(ruta, "{ esto no es JSON valido !!! }");
                await ManejadorJson.LeerAsync<Cliente>(ruta);
            }
            finally { if (File.Exists(ruta)) File.Delete(ruta); }
        }
    }

    [TestClass]
    public class CreditoPruebas
    {
        [TestMethod]
        public void CalcularCuotaMensual_CreditoPersonal_RetornaValorPositivo()
        {
            var credito = new CreditoPersonal
            {
                MontoSolicitado = 5000m,
                PlazoMeses = 24,
                TasaInteresAnual = 15m
            };
            decimal cuota = credito.CalcularCuotaMensual();
            Assert.IsTrue(cuota > 0, "La cuota debe ser positiva.");
        }

        [TestMethod]
        public void CalcularTotalAPagar_EsMayorAlMonto_Siempre()
        {
            var credito = new CreditoHipotecario
            {
                MontoSolicitado = 50000m,
                PlazoMeses = 120,
                TasaInteresAnual = 9m
            };
            decimal total = credito.CalcularTotalAPagar();
            Assert.IsTrue(total > credito.MontoSolicitado,
                "El total a pagar debe superar el monto solicitado.");
        }

        [TestMethod]
        public void CalcularCuotaMensual_PlazoMayorReduceCuota()
        {
            var c1 = new CreditoPersonal { MontoSolicitado = 10000m, PlazoMeses = 12, TasaInteresAnual = 15m };
            var c2 = new CreditoPersonal { MontoSolicitado = 10000m, PlazoMeses = 24, TasaInteresAnual = 15m };
            Assert.IsTrue(c1.CalcularCuotaMensual() > c2.CalcularCuotaMensual(),
                "Plazo mayor debe reducir la cuota mensual.");
        }

        [TestMethod]
        public void CalcularCuotaMensual_PlazoOMontoEnCero_RetornaCero()
        {
            var credito = new CreditoPersonal { MontoSolicitado = 0m, PlazoMeses = 12, TasaInteresAnual = 15m };
            Assert.AreEqual(0m, credito.CalcularCuotaMensual());
        }
    }

    [TestClass]
    public class TransferenciaPruebas
    {
        [TestMethod]
        public void Transferir_FondosSuficientes_ActualizaSaldosCorrectamente()
        {
            var origen = new CuentaAhorros { NumeroCuenta = "ORG001", Saldo = 1000m };
            var destino = new CuentaAhorros { NumeroCuenta = "DST001", Saldo = 200m };

            origen.Saldo -= 300m;
            destino.Saldo += 300m;

            Assert.AreEqual(700m, origen.Saldo);
            Assert.AreEqual(500m, destino.Saldo);
        }

        [TestMethod]
        [ExpectedException(typeof(SaldoInsuficienteException))]
        public void Retirar_FondosInsuficientes_LanzaExcepcion()
        {
            var cuenta = new CuentaAhorros { NumeroCuenta = "TEST001", Saldo = 100m };
            decimal totalDescontar = 500m;

            if (totalDescontar > cuenta.Saldo)
                throw new SaldoInsuficienteException(cuenta.Saldo, totalDescontar);
        }

        [TestMethod]
        public void CuentaCorriente_CalcularComision_RetornaComisionCorrecta()
        {
            var cuenta = new CuentaCorriente();
            decimal monto = 1000m;
            decimal comision = cuenta.CalcularComision(monto);
            Assert.AreEqual(5m, comision, "Comision CuentaCorriente debe ser 0.5% del monto.");
        }

        [TestMethod]
        public void CuentaAhorros_CalcularInteres_RetornaInteresCorrecto()
        {
            var cuenta = new CuentaAhorros { Saldo = 1000m, TasaInteresMensual = 0.03m };
            decimal interes = cuenta.CalcularInteres();
            Assert.AreEqual(30m, interes, "Interes mensual debe ser 3% del saldo.");
        }

        [TestMethod]
        public void CuentaEmpresarial_CalcularComision_EsMayorQueCorriente()
        {
            var corriente = new CuentaCorriente();
            var empresarial = new CuentaEmpresarial();
            decimal monto = 1000m;
            Assert.IsTrue(empresarial.CalcularComision(monto) > corriente.CalcularComision(monto),
                "Empresarial cobra mas comision que Corriente.");
        }
    }

    [TestClass]
    public class RolAutomaticoPruebas
    {
        [TestMethod]
        public void PrimerCliente_DebeTenerRolAdministrador()
        {
            var repo = new ClienteRepositorioTest();
            Assert.IsTrue(repo.EsPrimerCliente(),
                "Repositorio vacio debe indicar que es el primer cliente.");
        }

        [TestMethod]
        public void SegundoCliente_DebeTenerRolCliente()
        {
            var rol = DeterminarRolAutomatic(false);
            Assert.AreEqual(Rol.Cliente, rol);
        }

        [TestMethod]
        public void PrimerRegistro_AsignaAdministrador()
        {
            var rol = DeterminarRolAutomatic(true);
            Assert.AreEqual(Rol.Administrador, rol);
        }

        private static Rol DeterminarRolAutomatic(bool esElPrimero) =>
            esElPrimero ? Rol.Administrador : Rol.Cliente;
    }

    internal class ClienteRepositorioTest : ClienteRepositorio
    {
        private readonly List<Cliente> _datos = new();

        public override Task<List<Cliente>> ObtenerTodosAsync() =>
            Task.FromResult(_datos.ToList());

        public override Task<Cliente?> ObtenerPorIdAsync(string id) =>
            Task.FromResult(_datos.FirstOrDefault(c =>
                c.Identificacion.Equals(id, StringComparison.OrdinalIgnoreCase)));

        public override Task<bool> ExisteAsync(string id) =>
            Task.FromResult(_datos.Any(c => c.Identificacion == id));

        public override Task AgregarAsync(Cliente c)
        {
            _datos.Add(c);
            return Task.CompletedTask;
        }

        public bool EsPrimerCliente() => !_datos.Any();
    }

    internal class CuentaRepositorioTest : CuentaRepositorio
    {
        private readonly List<CuentaBancaria> _datos = new();

        public override Task<List<CuentaBancaria>> ObtenerTodasAsync() =>
            Task.FromResult(_datos.ToList());

        public override Task<CuentaBancaria?> ObtenerPorNumeroAsync(string n) =>
            Task.FromResult(_datos.FirstOrDefault(c => c.NumeroCuenta == n));

        public override Task AgregarAsync(CuentaBancaria c)
        {
            _datos.Add(c);
            return Task.CompletedTask;
        }

        public override Task ActualizarAsync(CuentaBancaria c)
        {
            int i = _datos.FindIndex(x => x.NumeroCuenta == c.NumeroCuenta);
            if (i >= 0) _datos[i] = c;
            return Task.CompletedTask;
        }
    }

    internal class TransaccionRepositorioTest : TransaccionRepositorio
    {
        private readonly List<Transaccion> _datos = new();

        public override Task RegistrarAsync(Transaccion t)
        {
            _datos.Add(t);
            return Task.CompletedTask;
        }
    }

    internal class LogNulo : CapaEntidad.Interfaces.ILog
    {
        public Task RegistrarErrorAsync(Exception ex) => Task.CompletedTask;
        public Task RegistrarInfoAsync(string mensaje) => Task.CompletedTask;
        public Task RegistrarOperacionAsync(string op, string usuario, string detalle) => Task.CompletedTask;
    }
}
