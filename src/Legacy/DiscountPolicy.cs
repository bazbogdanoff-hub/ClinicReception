namespace ClinicReception.Legacy;

public sealed class DiscountPolicy
{
    public decimal For(decimal subtotal, PatientKind kind, int done)
    {
        decimal rate = 0m;
        if (kind == PatientKind.Vip) rate = PricingRules.VipRate;
        else if (kind == PatientKind.Staff) rate = PricingRules.StaffRate;
        else if (done > PricingRules.LoyalVisits) rate = PricingRules.LoyalRate;
        return Math.Min(subtotal * rate, PricingRules.MaxDiscount);
    }
}
