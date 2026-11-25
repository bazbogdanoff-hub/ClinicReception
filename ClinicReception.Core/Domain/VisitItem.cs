namespace ClinicReception.Core.Domain;

/// <summary>Незмінна позиція прийому: послуга, кількість і ціна.</summary>
public sealed record VisitItem
{
    /// <summary>Створює позицію прийому.</summary>
    /// <param name="serviceCode">Код послуги, не порожній.</param>
    /// <param name="quantity">Кількість, додатна.</param>
    /// <param name="unitPrice">Ціна за одиницю, не від'ємна.</param>
    public VisitItem(string serviceCode, int quantity, decimal unitPrice)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceCode);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
        ServiceCode = serviceCode;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    /// <summary>Код послуги.</summary>
    public string ServiceCode { get; }

    /// <summary>Кількість.</summary>
    public int Quantity { get; }

    /// <summary>Ціна за одиницю.</summary>
    public decimal UnitPrice { get; }

    /// <summary>Сума позиції: кількість, помножена на ціну.</summary>
    public decimal Amount => Quantity * UnitPrice;
}
