namespace ClinicReception.Legacy;

public sealed class DiscountPolicy
{
    // Порядок важливий: діє перше правило, яке підходить.
    private static readonly IDiscountRule[] Rules =
    {
        new VipDiscountRule(),
        new StaffDiscountRule(),
        new LoyalDiscountRule(),
    };

    public decimal For(decimal subtotal, PatientKind kind, int done)
    {
        decimal rate = Rules.FirstOrDefault(r => r.Matches(kind, done))?.Rate ?? 0m;
        return Math.Min(subtotal * rate, PricingRules.MaxDiscount);
    }
}
