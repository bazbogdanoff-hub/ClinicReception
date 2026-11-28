using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Application;

/// <summary>Ціна позиції зі знижкою за ставкою.</summary>
public sealed class DiscountPricingPolicy : IPricingPolicy
{
    private const decimal MaxRate = 0.5m;

    private readonly decimal _rate;

    /// <summary>Створює політику.</summary>
    /// <param name="rate">Ставка від 0 до 0,5.</param>
    public DiscountPricingPolicy(decimal rate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rate);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rate, MaxRate);
        _rate = rate;
    }

    /// <inheritdoc />
    public decimal PriceOf(VisitItem line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return line.Amount * (1m - _rate);
    }
}
