namespace ClinicReception.Core.Billing;

/// <summary>Позиція рахунку за прийом: код послуги, кількість і ціна.</summary>
public sealed class ServiceLine
{
    /// <summary>Код послуги.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Кількість.</summary>
    public int Quantity { get; set; }

    /// <summary>Ціна за одиницю.</summary>
    public decimal UnitPrice { get; set; }
}
