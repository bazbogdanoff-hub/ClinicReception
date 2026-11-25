namespace ClinicReception.Core.Domain;

/// <summary>Незмінні дані лікаря, до якого записують пацієнтів.</summary>
public sealed record Doctor
{
    /// <summary>Створює лікаря.</summary>
    /// <param name="code">Код лікаря, не порожній.</param>
    /// <param name="fullName">Прізвище, ім'я та по батькові.</param>
    /// <param name="specialty">Спеціальність.</param>
    /// <param name="consultationFee">Ціна консультації, не від'ємна.</param>
    public Doctor(string code, string fullName, string specialty, decimal consultationFee)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(specialty);
        ArgumentOutOfRangeException.ThrowIfNegative(consultationFee);
        Code = code;
        FullName = fullName;
        Specialty = specialty;
        ConsultationFee = consultationFee;
    }

    /// <summary>Код лікаря.</summary>
    public string Code { get; }

    /// <summary>Прізвище, ім'я та по батькові.</summary>
    public string FullName { get; }

    /// <summary>Спеціальність.</summary>
    public string Specialty { get; }

    /// <summary>Ціна консультації.</summary>
    public decimal ConsultationFee { get; }
}
