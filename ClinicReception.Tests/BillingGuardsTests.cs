using ClinicReception.Core.Billing;
using ClinicReception.Core.Legacy;

namespace ClinicReception.Tests;

/// <summary>Тести перевірок передумов: некоректний вхід має призводити до винятку.</summary>
public class BillingGuardsTests
{
    /// <summary>Порожній список послуг: ArgumentException.</summary>
    [Fact]
    public void Calculate_NoLines_ThrowsArgument()
    {
        Assert.Throws<ArgumentException>(() => BillingGuards.EnsureLinesValid(new List<ServiceLine>()));
    }

    /// <summary>Нульова кількість: ArgumentOutOfRangeException.</summary>
    [Fact]
    public void Calculate_ZeroQuantity_ThrowsRange()
    {
        ServiceLine line = new() { Code = "A1", Quantity = 0, UnitPrice = 10m };

        Assert.Throws<ArgumentOutOfRangeException>(() => BillingGuards.EnsureLineValid(line));
    }

    /// <summary>Пошта без символу @: ArgumentException.</summary>
    [Fact]
    public void Calculate_EmailWithoutAt_ThrowsArgument()
    {
        Assert.Throws<ArgumentException>(() => BillingGuards.EnsureHeaderValid(1, "Іваненко", "i.ex.com"));
    }
}
