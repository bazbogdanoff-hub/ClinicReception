namespace ClinicReception.Legacy;

public sealed class VipDiscountRule : IDiscountRule
{
    public decimal Rate => PricingRules.VipRate;

    public bool Matches(PatientKind kind, int done) => kind == PatientKind.Vip;
}
