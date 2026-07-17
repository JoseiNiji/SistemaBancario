namespace CapaEntidad
{
    /// <summary>
    /// Cuenta corriente con sobregiro permitido de $500 y comisión del 0.5% por transacción.
    /// No genera intereses.
    /// </summary>
    public class CuentaCorriente : CuentaBancaria
    {
        public decimal SobregiroPermitido { get; set; } = 500m;

        public override decimal CalcularComision(decimal monto) =>
            Math.Round(monto * 0.005m, 2);

        public override decimal CalcularInteres() => 0m;
    }
}
