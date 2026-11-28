namespace ClinicReception.Core.Domain;

/// <summary>Стан запису на прийом у його життєвому циклі.</summary>
public enum VisitStatus
{
    /// <summary>Призначено.</summary>
    Scheduled = 0,

    /// <summary>Підтверджено.</summary>
    Confirmed = 1,

    /// <summary>Проведено.</summary>
    Completed = 2,

    /// <summary>Скасовано.</summary>
    Cancelled = 3,

    /// <summary>Пацієнт не з'явився.</summary>
    NoShow = 4,
}
