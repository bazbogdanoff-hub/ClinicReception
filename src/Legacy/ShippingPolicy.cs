namespace ClinicReception.Legacy;

public sealed class ShippingPolicy
{
    public decimal For(decimal payable) =>
        payable < PricingRules.FreeShippingFrom ? PricingRules.ShippingCost : 0m;
}
