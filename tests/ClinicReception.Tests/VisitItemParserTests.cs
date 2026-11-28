using ClinicReception.App;

namespace ClinicReception.Tests;

/// <summary>Барикада не пропускає неправильний ввід.</summary>
public class VisitItemParserTests
{
    /// <summary>Неправильний ввід дає помилку, а не виняток.</summary>
    /// <param name="code">Код послуги.</param>
    /// <param name="quantity">Кількість.</param>
    /// <param name="price">Ціна.</param>
    [Theory]
    [InlineData("", "1", "100")]
    [InlineData("SRV-1", "дві", "100")]
    [InlineData("SRV-1", "0", "100")]
    [InlineData("SRV-1", "1", "2,50")]
    [InlineData("SRV-1", "1", "-5")]
    [InlineData("SRV-1", "-2", "100")]
    [InlineData("SRV-1", "1001", "100")]
    [InlineData("SRV-123456789012345678", "1", "100")]
    [InlineData("   ", "1", "100")]
    public void Parse_BadInput_ReturnsFailure(string code, string quantity, string price)
    {
        Assert.False(VisitItemParser.Parse(code, quantity, price).IsSuccess);
    }

    /// <summary>Правильний ввід дає позицію.</summary>
    [Fact]
    public void Parse_GoodInput_ReturnsItem()
    {
        Assert.Equal(5.00m, VisitItemParser.Parse("SRV-1", "2", "2.50").Value!.Amount);
    }

    /// <summary>Нечислові й завеликі значення не рахуються і не кидають винятків.</summary>
    [Fact]
    public void CountValidQuantities_MixedRows_CountsOnlyIntegers()
    {
        string[] rows = ["2", "дві", "99999999999", string.Empty, "7"];

        Assert.Equal(2, VisitItemParser.CountValidQuantities(rows));
    }
}
