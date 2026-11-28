using ClinicReception.App;
using ClinicReception.Core.Domain;
using Microsoft.Extensions.Logging.Abstractions;

namespace ClinicReception.Tests;

public class ConsoleTests
{
    [Fact]
    public void AskNumber_BadThenGood_RepeatsPrompt()
    {
        var output = new StringWriter();
        var console = new ConsoleIo(new StringReader("abc\n-1\n7\n"), output);

        Assert.Equal(7, console.AskNumber("Номер"));
        Assert.Contains("ціле число", output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void Menu_RuleViolation_ShowsMessageAndContinues()
    {
        var output = new StringWriter();
        var console = new ConsoleIo(new StringReader("1\n0\n"), output);
        var items = new List<MenuItem>
        {
            new("1", "Дія", () => throw new DomainRuleException("r", "заборонено")),
        };

        new Menu(console, items, NullLogger<Menu>.Instance).Run();

        Assert.Contains("Не можна: заборонено", output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void Menu_EndOfInput_Stops()
    {
        var output = new StringWriter();
        var console = new ConsoleIo(new StringReader(string.Empty), output);

        new Menu(console, [], NullLogger<Menu>.Instance).Run();

        Assert.Contains("вихід", output.ToString(), StringComparison.Ordinal);
    }
}
