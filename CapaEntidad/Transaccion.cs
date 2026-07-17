using System.Text.Json.Serialization;

namespace CapaEntidad
{
    /// <summary>
    /// Clase base abstracta para transacciones bancarias.
    /// Los subtipos (Depósito, Retiro, Transferencia) se discriminan en JSON
    /// mediante el campo "TipoTransaccion".
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "TipoTransaccion")]
    [JsonDerivedType(typeof(Deposito),     "Deposito")]
    [JsonDerivedType(typeof(Retiro),       "Retiro")]
    [JsonDerivedType(typeof(Transferencia),"Transferencia")]
    public abstract class Transaccion
    {
        public string   Id              { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public string   NumeroCuenta    { get; set; } = string.Empty;
        public decimal  Monto           { get; set; }
        public DateTime Fecha           { get; set; } = DateTime.Now;
        public string   Descripcion     { get; set; } = string.Empty;

        /// <summary>
        /// Devuelve el nombre del tipo de transacción (polimórfico).
        /// </summary>
        public abstract string ObtenerTipo();
    }

    /// <summary>
    /// Transacción de depósito en una cuenta bancaria.
    /// </summary>
    public class Deposito : Transaccion
    {
        public override string ObtenerTipo() => "Depósito";
    }

    /// <summary>
    /// Transacción de retiro desde una cuenta bancaria.
    /// </summary>
    public class Retiro : Transaccion
    {
        public override string ObtenerTipo() => "Retiro";
    }

    /// <summary>
    /// Transacción de transferencia entre cuentas bancarias.
    /// Incluye el número de cuenta destino.
    /// </summary>
    public class Transferencia : Transaccion
    {
        public string NumeroCuentaDestino { get; set; } = string.Empty;
        public override string ObtenerTipo() => "Transferencia";
    }
}
