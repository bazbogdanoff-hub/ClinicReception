namespace ClinicReception.Core.Errors;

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

    /// <summary>Створює виняток зі збереженням першопричини.</summary>
    /// <param name="rule">Ідентифікатор правила.</param>
    /// <param name="message">Пояснення.</param>
    /// <param name="inner">Початковий виняток.</param>
    public DomainRuleException(string rule, string message, Exception inner)
        : base(message, inner)
    {
        Rule = rule;
    }

    /// <summary>Ідентифікатор порушеного правила.</summary>
    public string Rule { get; }
}
