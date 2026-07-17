using System.Text.Json.Serialization;

namespace CapaEntidad
{
    /// <summary>
    /// Clase base abstracta para todos los tipos de cuenta bancaria.
    /// Implementa herencia, encapsulamiento y polimorfismo mediante métodos virtuales.
    /// Los subtipos se discriminan en JSON mediante el campo "TipoCuenta".
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "TipoCuenta")]
    [JsonDerivedType(typeof(CuentaAhorros),     "Ahorros")]
    [JsonDerivedType(typeof(CuentaCorriente),   "Corriente")]
    [JsonDerivedType(typeof(CuentaEmpresarial), "Empresarial")]
    public abstract class CuentaBancaria
    {
        public string   NumeroCuenta          { get; set; } = string.Empty;
        public string   IdentificacionCliente { get; set; } = string.Empty;
        public decimal  Saldo                 { get; set; }
        public DateTime FechaCreacion         { get; set; } = DateTime.Now;
        public bool     EstaBloqueada         { get; set; }

        /// <summary>
        /// Calcula la comisión aplicable según el tipo de cuenta (polimorfismo).
        /// </summary>
        public virtual decimal CalcularComision(decimal monto) => 0m;

        /// <summary>
        /// Calcula el interés generado según el tipo de cuenta (polimorfismo).
        /// </summary>
        public virtual decimal CalcularInteres() => 0m;
    }
}
