namespace ClinicReception.Core.Billing;

/// <summary>Стан запису на прийом під час розрахунку рахунку.</summary>
public enum BillingStatus
{
    /// <summary>Призначено.</summary>
    Scheduled,

    /// <summary>Підтверджено.</summary>
    Confirmed,

    /// <summary>Проведено.</summary>
    Completed,

    /// <summary>Пацієнт не з'явився.</summary>
    Missed,
}
