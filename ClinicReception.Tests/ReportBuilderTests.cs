using ClinicReception.Core.Reporting;

namespace ClinicReception.Tests;

/// <summary>Простий текстовий звіт.</summary>
public class ReportBuilderTests
{
    /// <summary>Заголовок великими літерами, далі рядки по порядку.</summary>
    [Fact]
    public void Build_TwoRows_PutsUpperTitleFirst()
    {
        string text = new ReportBuilder().Build(["перший", "другий"]);

        string[] lines = text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(["ЗВІТ", "перший", "другий"], lines);
    }
}
