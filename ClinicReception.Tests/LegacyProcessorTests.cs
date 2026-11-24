using ClinicReception.Core.Legacy;

namespace ClinicReception.Tests;

/// <summary>Характеризаційні тести успадкованого розрахунку: фіксують поточну поведінку.</summary>
public class LegacyProcessorTests
{
    private static readonly DateOnly _tuesday = new(2026, 3, 10);

    /// <summary>Постійний пацієнт: 1140 + 250 = 1390, знижка 7 %, збір не додається.</summary>
    [Fact]
    public void Process_RegularPatient_Returns1292()
    {
        List<ServiceLine> lines = new()
        {
            new ServiceLine { Code = "A1", Quantity = 12, UnitPrice = 100m },
            new ServiceLine { Code = "B2", Quantity = 1, UnitPrice = 250m },
        };

        decimal total = LegacyProcessor.Process(
            1,
            "Іваненко",
            "i@ex.com",
            true,
            lines,
            _tuesday,
            string.Empty,
            "Scheduled",
            false,
            60m,
            out string next);

        Assert.Equal(1292.70m, total);
        Assert.Equal("Confirmed", next);
    }

    /// <summary>Мала сума: знижка за кодом SALE10 і доплата реєстраційного збору.</summary>
    [Fact]
    public void Process_SmallOrder_AddsRegistrationFee()
    {
        List<ServiceLine> lines = new()
        {
            new ServiceLine { Code = "A1", Quantity = 2, UnitPrice = 200m },
        };

        decimal total = LegacyProcessor.Process(
            2,
            "Петренко",
            "p@ex.com",
            false,
            lines,
            _tuesday,
            "SALE10",
            "Confirmed",
            false,
            60m,
            out string next);

        Assert.Equal(420m, total);
        Assert.Equal("Completed", next);
    }

    /// <summary>Порожній список послуг: метод повертає -1, а не кидає виняток.</summary>
    [Fact]
    public void Process_NoLines_ReturnsMinusOne()
    {
        decimal total = LegacyProcessor.Process(
            3,
            "Коваль",
            "k@ex.com",
            false,
            new List<ServiceLine>(),
            _tuesday,
            string.Empty,
            "Scheduled",
            false,
            60m,
            out _);

        Assert.Equal(-1m, total);
    }
}
