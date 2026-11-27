namespace ClinicReception.Core.Domain;

/// <summary>Незмінні дані пацієнта клініки.</summary>
public sealed record Patient
{
    /// <summary>Створює пацієнта.</summary>
    /// <param name="id">Номер пацієнта, додатний.</param>
    /// <param name="fullName">Прізвище, ім'я та по батькові.</param>
    /// <param name="email">Пошта, містить символ @.</param>
    public Patient(int id, string fullName, string email)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        if (!email.Contains('@', StringComparison.Ordinal))
        {
            throw new ArgumentException("Пошта має містити символ @.", nameof(email));
        }

        Id = id;
        FullName = fullName;
        Email = email;
    }

    /// <summary>Номер пацієнта.</summary>
    public int Id { get; }

    /// <summary>Прізвище, ім'я та по батькові.</summary>
    public string FullName { get; }

    /// <summary>Електронна пошта.</summary>
    public string Email { get; }

    /// <summary>Чи має пацієнт страховку.</summary>
    public bool HasInsurance { get; init; }
}
