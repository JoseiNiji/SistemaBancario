namespace CapaEntidad
{
    /// <summary>
    /// Cuenta de ahorros con tasa de interés mensual del 3% y sin comisiones.
    /// </summary>
    public class CuentaAhorros : CuentaBancaria
    {
        public decimal TasaInteresMensual { get; set; } = 0.03m;

        public override decimal CalcularInteres() =>
            Math.Round(Saldo * TasaInteresMensual, 2);

        public override decimal CalcularComision(decimal monto) => 0m;
    }
}
