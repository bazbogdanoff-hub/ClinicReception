using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Application;

/// <summary>Вартість прийому: позиції за політикою, знижка за суму, округлення.</summary>
public sealed class VisitPricing
{
    private const decimal BulkThreshold = 1000m;

    private const decimal BulkDiscount = 50m;

    private const int MoneyDigits = 2;

    private readonly IPricingPolicy _policy;

    /// <summary>Створює розрахунок.</summary>
    /// <param name="policy">Політика ціни позиції.</param>
    public VisitPricing(IPricingPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        _policy = policy;
    }

    /// <summary>Сума до сплати.</summary>
    /// <param name="appointment">Запис.</param>
    /// <returns>Сума з копійками, половина округлюється від нуля.</returns>
    public decimal TotalOf(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        decimal sum = appointment.Items.Sum(_policy.PriceOf);
        if (sum > BulkThreshold)
        {
            sum -= BulkDiscount;
        }

        return Math.Round(sum, MoneyDigits, MidpointRounding.AwayFromZero);
    }
}
