namespace ClinicReception.Core.Reporting;

/// <summary>Виведення готового звіту в заданий потік.</summary>
public sealed class VisitReportPrinter
{
    private readonly TextWriter _output;

    /// <summary>Створює друкар звітів.</summary>
    /// <param name="output">Куди писати звіт.</param>
    public VisitReportPrinter(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    /// <summary>Пише звіт у потік.</summary>
    /// <param name="report">Текст звіту, не порожній.</param>
    public void Print(string report)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(report);
        _output.Write(report);
    }
}
