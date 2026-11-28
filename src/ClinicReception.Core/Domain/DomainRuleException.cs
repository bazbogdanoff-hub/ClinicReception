namespace ClinicReception.Core.Domain;

/// <summary>Порушено правило предметної області.</summary>
public class DomainRuleException : Exception
{
    /// <summary>Створює виняток для порушеного правила.</summary>
    /// <param name="rule">Ідентифікатор правила, наприклад appointment.editable.</param>
    /// <param name="message">Пояснення з конкретними значеннями.</param>
    public DomainRuleException(string rule, string message)
        : base(message)
    {
        Rule = rule;
    }

    /// <summary>Ідентифікатор порушеного правила.</summary>
    public string Rule { get; }
}
