using ClinicReception.Core;

namespace ClinicReception.Tests;

/// <summary>Тести старого класу Visit із ЛР2: гроші, стани та перевірки.</summary>
public class VisitTests
{
    /// <summary>Постійному пацієнту понад 1000 грн скидаємо 10 % і додаємо ПДВ.</summary>
    [Fact]
    public void CalculateTotal_RegularOverThreshold_AppliesTenPercent()
    {
        Visit visit = NewVisit(1, 2, 600m);

        Assert.Equal(1296m, visit.CalculateTotal(true));
    }

    /// <summary>Великий чек звичайного пацієнта отримує 15 %.</summary>
    [Fact]
    public void CalculateTotal_BigSum_AppliesBulkDiscount()
    {
        Visit visit = NewVisit(1, 1, 6000m);

        Assert.Equal(6120m, visit.CalculateTotal(false));
    }

    /// <summary>Понад десять позицій знімає 100 грн, але в мінус сума не йде.</summary>
    /// <param name="price">Ціна однієї позиції.</param>
    /// <param name="expected">Очікувана сума з ПДВ.</param>
    [Theory]
    [InlineData(10, 12)]
    [InlineData(1, 0)]
    public void CalculateTotal_ManyLines_SubtractsAndNeverNegative(int price, int expected)
    {
        Visit visit = NewVisit(11, 1, price);

        Assert.Equal(expected, visit.CalculateTotal(false));
    }

    /// <summary>Дозволені переходи проходять, а з проведеного назад не можна.</summary>
    [Fact]
    public void TryChangeStatus_AllowedAndForbidden_ReturnsExpected()
    {
        Visit visit = NewVisit(1, 1, 10m);
        Visit cancelled = NewVisit(1, 1, 10m);

        Assert.True(visit.TryChangeStatus(1));
        Assert.True(visit.TryChangeStatus(2));
        Assert.False(visit.TryChangeStatus(1));
        Assert.True(cancelled.TryChangeStatus(3));
    }

    /// <summary>Без послуг запис некоректний, з послугою — коректний.</summary>
    [Fact]
    public void IsValid_DependsOnLines()
    {
        Assert.False(new Visit("A-1", "Іваненко").IsValid());
        Assert.True(NewVisit(1, 1, 10m).IsValid());
    }

    /// <summary>Пошук знаходить за номером або чесно повертає null.</summary>
    [Fact]
    public void FindById_KnownAndUnknown()
    {
        Visit visit = NewVisit(1, 1, 10m);
        List<Visit> all = [visit];

        Assert.Same(visit, Visit.FindById(all, "A-1"));
        Assert.Null(Visit.FindById(all, "A-2"));
    }

    /// <summary>У звіті є позиція та підсумок.</summary>
    [Fact]
    public void BuildReport_ListsLineAndTotal()
    {
        string report = NewVisit(1, 2, 10m).BuildReport();

        Assert.Contains("Послуга: SRV", report, StringComparison.Ordinal);
        Assert.Contains("Разом: 24", report, StringComparison.Ordinal);
    }

    private static Visit NewVisit(int lines, int quantity, decimal price)
    {
        var visit = new Visit("A-1", "Іваненко");
        for (int i = 0; i < lines; i++)
        {
            visit.AddItem("SRV", quantity, price);
        }

        return visit;
    }
}
