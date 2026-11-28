using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

public class VisitPricingTests
{
    private static Appointment With(params decimal[] prices)
    {
        var appointment = Sample.Appointment();
        foreach (decimal price in prices)
        {
            appointment.AddItem(new VisitItem("SRV", 1, price));
        }

        return appointment;
    }

    [Theory]
    [InlineData(1000, 1000)]
    [InlineData(1000.01, 950.01)]
    [InlineData(1200, 1150)]
    [InlineData(0, 0)]
    public void TotalOf_Threshold_SubtractsFiftyOnlyAbove(double price, double expected)
    {
        var pricing = new VisitPricing(new RegularPricingPolicy());

        Assert.Equal((decimal)expected, pricing.TotalOf(With((decimal)price)));
    }

    [Fact]
    public void TotalOf_HalfKopiyka_RoundsAwayFromZeroOnce()
    {
        var pricing = new VisitPricing(new DiscountPricingPolicy(0.5m));

        Assert.Equal(0.03m, pricing.TotalOf(With(0.03m, 0.02m)));
    }

    [Fact]
    public void TotalOf_NoItems_IsZero()
    {
        var pricing = new VisitPricing(new RegularPricingPolicy());

        Assert.Equal(0m, pricing.TotalOf(Sample.Appointment()));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(0.51)]
    public void DiscountPolicy_RateOutOfRange_Throws(double rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new DiscountPricingPolicy((decimal)rate));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, -1)]
    public void VisitItem_BadNumbers_Throws(int quantity, int price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new VisitItem("SRV", quantity, price));
    }
}
