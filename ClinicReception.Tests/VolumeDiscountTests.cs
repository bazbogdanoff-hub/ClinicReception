using ClinicReception.Core.Billing;

namespace ClinicReception.Tests;

/// <summary>Знижка за обсягом: тести за класами еквівалентності та межами.</summary>
public class VolumeDiscountTests
{
    /// <summary>Нульова сума: знижки немає.</summary>
    [Fact]
    public void VolumeDiscountOf_ZeroAmount_ReturnsZero()
    {
        // Arrange
        decimal amount = 0m;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(amount);

        // Assert
        Assert.Equal(0m, actual);
    }

    /// <summary>Звичайна мала сума: знижки немає.</summary>
    [Fact]
    public void VolumeDiscountOf_SmallAmount_ReturnsZero()
    {
        // Arrange
        decimal amount = 1500m;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(amount);

        // Assert
        Assert.Equal(0m, actual);
    }

    /// <summary>Рівно 2000: межа ще без знижки.</summary>
    [Fact]
    public void VolumeDiscountOf_ExactlyMediumBorder_ReturnsZero()
    {
        // Arrange
        decimal amount = 2000m;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(amount);

        // Assert
        Assert.Equal(0m, actual);
    }

    /// <summary>Щойно понад 2000: середня знижка 5 %.</summary>
    [Fact]
    public void VolumeDiscountOf_AboveMediumBorder_ReturnsFivePercent()
    {
        // Arrange
        decimal amount = 2001m;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(amount);

        // Assert
        Assert.Equal(100.05m, actual);
    }

    /// <summary>Рівно 5000: ще середня знижка.</summary>
    [Fact]
    public void VolumeDiscountOf_ExactlyLargeBorder_ReturnsFivePercent()
    {
        // Arrange
        decimal amount = 5000m;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(amount);

        // Assert
        Assert.Equal(250m, actual);
    }

    /// <summary>Щойно понад 5000: велика знижка 10 %.</summary>
    [Fact]
    public void VolumeDiscountOf_AboveLargeBorder_ReturnsTenPercent()
    {
        // Arrange
        decimal amount = 5001m;

        // Act
        decimal actual = VisitTotalCalculator.VolumeDiscountOf(amount);

        // Assert
        Assert.Equal(500.10m, actual);
    }

    /// <summary>Від'ємна сума відхиляється.</summary>
    [Fact]
    public void VolumeDiscountOf_NegativeAmount_Throws()
    {
        // Arrange
        decimal amount = -0.01m;

        // Act
        Action act = () => VisitTotalCalculator.VolumeDiscountOf(amount);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
