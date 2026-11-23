namespace ClinicReception.Core.Domain;

/// <summary>Лікар, до якого записують пацієнтів.</summary>
public sealed class Doctor
{
    /// <summary>Код лікаря.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Прізвище, ім'я та по батькові.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Спеціальність.</summary>
    public string Specialty { get; init; } = string.Empty;

    /// <summary>Ціна консультації.</summary>
    public decimal ConsultationFee { get; init; }
}
