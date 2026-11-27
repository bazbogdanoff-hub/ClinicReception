namespace ClinicReception.Legacy;

public sealed class StaffDiscountRule : IDiscountRule
{
    public decimal Rate => PricingRules.StaffRate;

    public bool Matches(PatientKind kind, int done) => kind == PatientKind.Staff;
}
