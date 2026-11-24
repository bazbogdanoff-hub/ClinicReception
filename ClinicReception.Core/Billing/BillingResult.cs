namespace ClinicReception.Core.Billing;

/// <summary>Результат розрахунку.</summary>
/// <param name="Total">Сума до сплати.</param>
/// <param name="Status">Стан запису після розрахунку.</param>
public sealed record BillingResult(decimal Total, BillingStatus Status);
