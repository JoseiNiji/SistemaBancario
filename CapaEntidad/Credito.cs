using System.Text.Json.Serialization;

namespace CapaEntidad
{
    /// <summary>
    /// Estados posibles de un crédito en el sistema.
    /// </summary>
    public enum EstadoCredito { Pendiente, Aprobado, Rechazado, Pagado }

    /// <summary>
    /// Clase base abstracta para los diferentes tipos de crédito.
    /// Implementa polimorfismo con subtipos discriminados por "TipoCredito" en JSON.
    /// Proporciona cálculos de amortización francesa (cuota mensual, total a pagar, intereses).
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "TipoCredito")]
    [JsonDerivedType(typeof(CreditoPersonal),     "Personal")]
    [JsonDerivedType(typeof(CreditoHipotecario),  "Hipotecario")]
    [JsonDerivedType(typeof(CreditoEmpresarial),  "Empresarial")]
    public abstract class Credito
    {
        public string       Id                    { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public string       IdentificacionCliente { get; set; } = string.Empty;
        public decimal      MontoSolicitado       { get; set; }
        public int          PlazoMeses            { get; set; }
        public decimal      TasaInteresAnual      { get; set; }
        public EstadoCredito Estado               { get; set; } = EstadoCredito.Pendiente;
        public DateTime     FechaSolicitud        { get; set; } = DateTime.Now;
        public DateTime?    FechaAprobacion       { get; set; }

        /// <summary>
        /// Calcula la cuota mensual usando el método de amortización francés.
        /// Fórmula: Cuota = Monto * i * (1+i)^n / ((1+i)^n - 1)
        /// donde i = tasa mensual, n = número de meses.
        /// </summary>
        public decimal CalcularCuotaMensual()
        {
            if (PlazoMeses <= 0 || MontoSolicitado <= 0) return 0m;
            decimal tasaMensual = TasaInteresAnual / 12m / 100m;
            if (tasaMensual == 0) return Math.Round(MontoSolicitado / PlazoMeses, 2);
            double factor = Math.Pow((double)(1 + tasaMensual), PlazoMeses);
            return Math.Round(MontoSolicitado * tasaMensual * (decimal)factor / ((decimal)factor - 1), 2);
        }

        /// <summary>
        /// Total a pagar durante toda la vida del crédito (cuota * plazo).
        /// </summary>
        public decimal CalcularTotalAPagar() =>
            Math.Round(CalcularCuotaMensual() * PlazoMeses, 2);

        /// <summary>
        /// Total de intereses generados (total a pagar - monto solicitado).
        /// </summary>
        public decimal CalcularTotalIntereses() =>
            Math.Round(CalcularTotalAPagar() - MontoSolicitado, 2);

        /// <summary>
        /// Devuelve el nombre del tipo de crédito (polimórfico).
        /// </summary>
        public abstract string ObtenerTipo();
    }

    /// <summary>
    /// Crédito personal con tasa de interés anual del 15%.
    /// </summary>
    public class CreditoPersonal : Credito
    {
        public CreditoPersonal() { TasaInteresAnual = 15m; }
        public override string ObtenerTipo() => "Personal";
    }

    /// <summary>
    /// Crédito hipotecario con tasa de interés anual del 9%.
    /// Incluye dirección del inmueble como información adicional.
    /// </summary>
    public class CreditoHipotecario : Credito
    {
        public string DireccionInmueble { get; set; } = string.Empty;
        public CreditoHipotecario() { TasaInteresAnual = 9m; }
        public override string ObtenerTipo() => "Hipotecario";
    }

    /// <summary>
    /// Crédito empresarial con tasa de interés anual del 12%.
    /// Incluye razón social de la empresa.
    /// </summary>
    public class CreditoEmpresarial : Credito
    {
        public string RazonSocial { get; set; } = string.Empty;
        public CreditoEmpresarial() { TasaInteresAnual = 12m; }
        public override string ObtenerTipo() => "Empresarial";
    }
}
