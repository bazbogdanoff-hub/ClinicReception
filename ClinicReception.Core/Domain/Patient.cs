namespace ClinicReception.Core.Domain;

/// <summary>Пацієнт клініки.</summary>
public sealed class Patient
{
    /// <summary>Номер пацієнта.</summary>
    public int Id { get; init; }

    /// <summary>Прізвище, ім'я та по батькові.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Чи має пацієнт страховку.</summary>
    public bool HasInsurance { get; init; }
}
