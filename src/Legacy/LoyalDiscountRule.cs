namespace ClinicReception.Legacy;

public sealed class LoyalDiscountRule : IDiscountRule
{
    public decimal Rate => PricingRules.LoyalRate;

    public bool Matches(PatientKind kind, int done) => done > PricingRules.LoyalVisits;
}
