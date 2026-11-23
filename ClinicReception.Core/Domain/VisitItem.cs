namespace ClinicReception.Core.Domain;

/// <summary>Позиція прийому: послуга, кількість і ціна.</summary>
public sealed class VisitItem
{
    /// <summary>Код послуги.</summary>
    public string ServiceCode { get; init; } = string.Empty;

    /// <summary>Кількість.</summary>
    public int Quantity { get; init; }

    /// <summary>Ціна за одиницю.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Сума позиції: кількість, помножена на ціну.</summary>
    public decimal Amount => Quantity * UnitPrice;
}
