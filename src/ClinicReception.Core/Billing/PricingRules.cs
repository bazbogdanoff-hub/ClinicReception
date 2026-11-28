namespace ClinicReception.Core.Billing;

/// <summary>Правила ціноутворення: пороги, ставки знижок і коди знижок.</summary>
public static class PricingRules
{
    /// <summary>Кількість одиниць послуги, від якої діє гуртова знижка.</summary>
    public const int BulkQuantity = 10;

    /// <summary>Ставка гуртової знижки.</summary>
    public const decimal BulkRate = 0.05m;

    /// <summary>Ставка знижки постійного пацієнта.</summary>
    public const decimal RegularPatientRate = 0.07m;

    /// <summary>Сума, понад яку діє велика знижка за обсягом.</summary>
    public const decimal LargeOrderFrom = 5000m;

    /// <summary>Ставка великої знижки за обсягом.</summary>
    public const decimal LargeOrderRate = 0.10m;

    /// <summary>Сума, понад яку діє середня знижка за обсягом.</summary>
    public const decimal MediumOrderFrom = 2000m;

    /// <summary>Ставка середньої знижки за обсягом.</summary>
    public const decimal MediumOrderRate = 0.05m;

    /// <summary>Більше цього за великий чек не скидаємо.</summary>
    public const decimal MaxVolumeDiscount = 800m;

    /// <summary>Ставка знижки для запису на неділю.</summary>
    public const decimal WeekendRate = 0.02m;

    /// <summary>Ставка знижки за кодом SALE10.</summary>
    public const decimal PromoSaleRate = 0.10m;

    /// <summary>Фіксована знижка за кодом MINUS200.</summary>
    public const decimal PromoFixed = 200m;

    /// <summary>Сума, понад яку діє фіксована знижка.</summary>
    public const decimal PromoFixedFrom = 1000m;

    /// <summary>Сума, від якої реєстраційний збір не стягується.</summary>
    public const decimal NoFeeFrom = 1000m;

    /// <summary>Код знижки у відсотках.</summary>
    public const string SalePromo = "SALE10";

    /// <summary>Код фіксованої знижки.</summary>
    public const string FixedPromo = "MINUS200";
}
