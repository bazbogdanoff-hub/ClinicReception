namespace ClinicReception.Core.Billing;

/// <summary>Розрахунок суми до сплати за прийом із виділених підпрограм.</summary>
public static class VisitTotalCalculator
{
    /// <summary>Рахує суму позицій із гуртовою знижкою.</summary>
    /// <param name="lines">Позиції рахунку.</param>
    /// <returns>Сума позицій.</returns>
    public static decimal SubtotalOf(IReadOnlyList<ServiceLine> lines)
    {
        BillingGuards.EnsureLinesValid(lines);
        decimal subtotal = 0m;
        foreach (ServiceLine line in lines)
        {
            decimal sum = line.Quantity * line.UnitPrice;
            if (line.Quantity >= PricingRules.BulkQuantity)
            {
                sum -= sum * PricingRules.BulkRate;
            }

            subtotal += sum;
        }

        return subtotal;
    }

    /// <summary>Рахує знижку постійного пацієнта.</summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="isRegularPatient">Чи є пацієнт постійним.</param>
    /// <returns>Розмір знижки.</returns>
    public static decimal PatientDiscountOf(decimal amount, bool isRegularPatient)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        return isRegularPatient ? amount * PricingRules.RegularPatientRate : 0m;
    }

    /// <summary>Рахує знижку за обсягом замовлення.</summary>
    /// <param name="amount">Поточна сума.</param>
    /// <returns>Розмір знижки.</returns>
    public static decimal VolumeDiscountOf(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        if (amount > PricingRules.LargeOrderFrom)
        {
            decimal discount = amount * PricingRules.LargeOrderRate;
            if (discount > PricingRules.MaxVolumeDiscount)
            {
                discount = PricingRules.MaxVolumeDiscount;
            }

            return discount;
        }

        if (amount > PricingRules.MediumOrderFrom)
        {
            return amount * PricingRules.MediumOrderRate;
        }

        return 0m;
    }

    /// <summary>Рахує знижку за кодом знижки.</summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="promoCode">Код знижки або <c>null</c>.</param>
    /// <returns>Розмір знижки.</returns>
    public static decimal PromoDiscountOf(decimal amount, string? promoCode)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        return promoCode switch
        {
            PricingRules.SalePromo => amount * PricingRules.PromoSaleRate,
            PricingRules.FixedPromo when amount > PricingRules.PromoFixedFrom
                => PricingRules.PromoFixed,
            _ => 0m,
        };
    }

    /// <summary>Рахує знижку за запис на неділю.</summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="createdAt">Дата створення запису.</param>
    /// <returns>Розмір знижки.</returns>
    public static decimal WeekendDiscountOf(decimal amount, DateOnly createdAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        return createdAt.DayOfWeek == DayOfWeek.Sunday ? amount * PricingRules.WeekendRate : 0m;
    }

    /// <summary>Рахує реєстраційний збір.</summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="registrationFee">Розмір збору для малих сум.</param>
    /// <returns>Збір, який додається до суми.</returns>
    public static decimal RegistrationFeeOf(decimal amount, decimal registrationFee)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentOutOfRangeException.ThrowIfNegative(registrationFee);
        return amount < PricingRules.NoFeeFrom ? registrationFee : 0m;
    }

    /// <summary>Визначає наступний стан запису.</summary>
    /// <param name="current">Поточний стан.</param>
    /// <param name="total">Сума до сплати.</param>
    /// <returns>Стан після розрахунку.</returns>
    public static BillingStatus NextStatusOf(BillingStatus current, decimal total)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(total);
        return current switch
        {
            BillingStatus.Scheduled when total > 0m => BillingStatus.Confirmed,
            BillingStatus.Confirmed => BillingStatus.Completed,
            _ => current,
        };
    }

    /// <summary>Рахує суму до сплати й наступний стан запису.</summary>
    /// <param name="request">Запит на розрахунок.</param>
    /// <returns>Сума до сплати і стан після розрахунку.</returns>
    public static BillingResult Calculate(BillingRequest request)
    {
        BillingGuards.EnsureRequestValid(request);
        decimal total = SubtotalOf(request.Lines);
        total -= PatientDiscountOf(total, request.Patient.IsRegular);
        total -= VolumeDiscountOf(total);
        total -= PromoDiscountOf(total, request.PromoCode);
        total -= WeekendDiscountOf(total, request.CreatedAt);
        total += RegistrationFeeOf(total, request.RegistrationFee);
        total = request.Status == BillingStatus.Missed ? 0m : Math.Round(Math.Max(total, 0m), 2);
        return new BillingResult(total, NextStatusOf(request.Status, total));
    }
}
