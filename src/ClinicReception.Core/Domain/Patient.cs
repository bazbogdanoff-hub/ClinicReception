namespace ClinicReception.Core.Domain;

/// <summary>Пацієнт клініки.</summary>
public sealed record Patient
{
    /// <summary>Створює пацієнта.</summary>
    /// <param name="id">Номер, більший за нуль.</param>
    /// <param name="fullName">Ім'я.</param>
    /// <param name="email">Пошта з символом @.</param>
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

    /// <summary>Номер.</summary>
    public int Id { get; }

    /// <summary>Ім'я.</summary>
    public string FullName { get; }

    /// <summary>Пошта.</summary>
    public string Email { get; }
}
