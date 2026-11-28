using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Pricing;

/// <summary>Повна ціна без знижки.</summary>
public sealed class RegularPricingPolicy : IPricingPolicy
{
    /// <inheritdoc />
    public decimal PriceOf(VisitItem line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return line.Amount;
    }
}
