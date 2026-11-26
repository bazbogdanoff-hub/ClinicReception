namespace ClinicReception.Core.Legacy;

/// <summary>Стара позиція запису з відкритими властивостями.</summary>
public class LegacyLine
{
    /// <summary>Код послуги.</summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>Кількість.</summary>
    public int Quantity { get; set; }

    /// <summary>Ціна за одиницю.</summary>
    public decimal UnitPrice { get; set; }
}
