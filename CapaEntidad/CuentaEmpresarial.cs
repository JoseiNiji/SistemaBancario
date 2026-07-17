namespace CapaEntidad
{
    /// <summary>
    /// Cuenta empresarial con límite de transferencia de $10,000,
    /// tasa de interés mensual del 1% y comisión del 1% por transacción.
    /// </summary>
    public class CuentaEmpresarial : CuentaBancaria
    {
        public decimal LimiteTransferencia   { get; set; } = 10000m;
        public decimal TasaInteresMensual    { get; set; } = 0.01m;

        public override decimal CalcularComision(decimal monto) =>
            Math.Round(monto * 0.01m, 2);

        public override decimal CalcularInteres() =>
            Math.Round(Saldo * TasaInteresMensual, 2);
    }
}
