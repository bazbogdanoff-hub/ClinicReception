namespace ClinicReception.Core.Billing;

/// <summary>Вхідні дані розрахунку суми до сплати.</summary>
/// <param name="VisitId">Номер запису.</param>
/// <param name="Patient">Дані пацієнта.</param>
/// <param name="Lines">Позиції рахунку.</param>
/// <param name="CreatedAt">Дата створення запису.</param>
/// <param name="PromoCode">Код знижки або <c>null</c>.</param>
/// <param name="Status">Поточний стан запису.</param>
/// <param name="RegistrationFee">Реєстраційний збір для малих сум.</param>
public sealed record BillingRequest(
    int VisitId,
    PatientInfo Patient,
    IReadOnlyList<ServiceLine> Lines,
    DateOnly CreatedAt,
    string? PromoCode,
    BillingStatus Status,
    decimal RegistrationFee);
