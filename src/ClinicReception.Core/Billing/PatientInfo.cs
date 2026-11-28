namespace ClinicReception.Core.Billing;

/// <summary>Дані пацієнта, потрібні для рахунку.</summary>
/// <param name="Name">Прізвище пацієнта.</param>
/// <param name="Email">Пошта пацієнта.</param>
/// <param name="IsRegular">Чи є пацієнт постійним.</param>
public sealed record PatientInfo(string Name, string Email, bool IsRegular);
