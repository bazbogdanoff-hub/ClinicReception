namespace ClinicReception.Core.Billing;

/// <summary>Перевірки передумов для розрахунку рахунку.</summary>
internal static class BillingGuards
{
    /// <summary>Перевіряє номер запису, прізвище та пошту пацієнта.</summary>
    /// <param name="visitId">Номер запису, додатний.</param>
    /// <param name="patientName">Прізвище пацієнта, не порожнє.</param>
    /// <param name="patientEmail">Пошта пацієнта, містить символ @.</param>
    public static void EnsureHeaderValid(int visitId, string patientName, string patientEmail)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(visitId);
        ArgumentException.ThrowIfNullOrWhiteSpace(patientName);
        ArgumentException.ThrowIfNullOrWhiteSpace(patientEmail);
        if (!patientEmail.Contains('@', StringComparison.Ordinal))
        {
            throw new ArgumentException("Пошта має містити символ @.", nameof(patientEmail));
        }
    }

    /// <summary>Перевіряє одну позицію рахунку.</summary>
    /// <param name="line">Позиція: код не порожній, кількість додатна, ціна не від'ємна.</param>
    public static void EnsureLineValid(ServiceLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentException.ThrowIfNullOrWhiteSpace(line.Code);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(line.Quantity, nameof(line.Quantity));
        ArgumentOutOfRangeException.ThrowIfNegative(line.UnitPrice, nameof(line.UnitPrice));
    }

    /// <summary>Перевіряє список позицій: він не порожній і кожна позиція коректна.</summary>
    /// <param name="lines">Позиції рахунку.</param>
    public static void EnsureLinesValid(IReadOnlyList<ServiceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        if (lines.Count == 0)
        {
            throw new ArgumentException("Рахунок не містить жодної послуги.", nameof(lines));
        }

        foreach (ServiceLine line in lines)
        {
            EnsureLineValid(line);
        }
    }

    /// <summary>Перевіряє весь запит на розрахунок разом.</summary>
    /// <param name="request">Запит: заголовок, позиції й збір мають бути коректні.</param>
    public static void EnsureRequestValid(BillingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Patient);
        EnsureHeaderValid(request.VisitId, request.Patient.Name, request.Patient.Email);
        EnsureLinesValid(request.Lines);
        ArgumentOutOfRangeException.ThrowIfNegative(request.RegistrationFee);
    }
}
