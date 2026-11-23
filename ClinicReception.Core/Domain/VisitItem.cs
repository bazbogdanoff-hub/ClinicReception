namespace ClinicReception.Core.Domain;

/// <summary>Позиція прийому: послуга, кількість і ціна.</summary>
public sealed class VisitItem
{
    public string ServiceCode { get; init; } = string.Empty;

    public int Quantity { get; init; }

    public decimal UnitPrice { get; init; }

    public decimal Amount => Quantity * UnitPrice;
}
