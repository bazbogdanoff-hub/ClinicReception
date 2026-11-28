using ClinicReception.Core.Billing;

namespace ClinicReception.Tests;

/// <summary>Знижка за обсягом: тести за класами еквівалентності та межами.</summary>
public class VolumeDiscountTests
{
    /// <summary>Сума з кожного класу та по обидва боки меж 2000 і 5000.</summary>
    /// <param name="amount">Сума замовлення.</param>
    /// <param name="expected">Очікувана знижка.</param>
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1500, 0)]
    [InlineData(2000, 0)]
    [InlineData(2001, 100.05)]
    [InlineData(5000, 250)]
    [InlineData(5001, 500.10)]
    [InlineData(8000, 800)]
    [InlineData(8001, 800)]
    public void VolumeDiscountOf_Boundaries_MatchesTable(double amount, double expected)
    {
        // Arrange: decimal не є константою компіляції, тому в атрибутах double.
        decimal sum = (decimal)amount;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(sum);

        // Assert
        Assert.Equal((decimal)expected, actual);
    }

    /// <summary>Навіть за дуже великої суми більше 800 грн не скидаємо.</summary>
    [Fact]
    public void VolumeDiscountOf_HugeAmount_IsCappedAtMax()
    {
        // Arrange
        decimal sum = 10000m;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(sum);

        // Assert
        Assert.Equal(800m, actual);
    }

    /// <summary>Від'ємна сума відхиляється з назвою параметра.</summary>
    /// <param name="amount">Некоректна сума.</param>
    [Theory]
    [InlineData(-0.01)]
    [InlineData(-1000)]
    public void VolumeDiscountOf_NegativeAmount_ThrowsOutOfRange(double amount)
    {
        // Arrange
        decimal sum = (decimal)amount;

        // Act
        Action act = () => VisitTotalCalculator.VolumeDiscountOf(sum);

        // Assert
        var error = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("amount", error.ParamName);
    }
}
