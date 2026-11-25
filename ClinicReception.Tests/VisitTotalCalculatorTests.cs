using ClinicReception.Core.Billing;
using ClinicReception.Core.Reporting;

namespace ClinicReception.Tests;

/// <summary>Характеризаційні тести розрахунку: числа обчислено вручну за вихідним методом.</summary>
public class VisitTotalCalculatorTests
{
    private static readonly DateOnly _tuesday = new(2026, 3, 10);

    /// <summary>Постійний пацієнт: 1140 + 250 = 1390, знижка 7 %, збір не додається.</summary>
    [Fact]
    public void Calculate_RegularPatient_Returns1292()
    {
        BillingRequest request = BuildSampleRequest();

        BillingResult result = VisitTotalCalculator.Calculate(request);

        Assert.Equal(1292.70m, result.Total);
        Assert.Equal(BillingStatus.Confirmed, result.Status);
    }

    /// <summary>Мала сума: знижка за кодом SALE10 і доплата реєстраційного збору.</summary>
    [Fact]
    public void Calculate_SmallOrder_AddsRegistrationFee()
    {
        BillingRequest request = new(
            VisitId: 2,
            Patient: new PatientInfo("Петренко", "p@ex.com", false),
            Lines: new List<ServiceLine>
            {
                new() { Code = "A1", Quantity = 2, UnitPrice = 200m },
            },
            CreatedAt: _tuesday,
            PromoCode: "SALE10",
            Status: BillingStatus.Confirmed,
            RegistrationFee: 60m);

        BillingResult result = VisitTotalCalculator.Calculate(request);

        Assert.Equal(420m, result.Total);
        Assert.Equal(BillingStatus.Completed, result.Status);
    }

    /// <summary>Пацієнт не з'явився: сума нульова, стан не змінюється.</summary>
    [Fact]
    public void Calculate_Missed_ReturnsZero()
    {
        BillingRequest request = BuildSampleRequest() with { Status = BillingStatus.Missed };

        BillingResult result = VisitTotalCalculator.Calculate(request);

        Assert.Equal(0m, result.Total);
        Assert.Equal(BillingStatus.Missed, result.Status);
    }

    /// <summary>Звіт містить рядок із сумою, без виведення в консоль.</summary>
    [Fact]
    public void TextOf_ContainsTotalLine()
    {
        BillingRequest request = BuildSampleRequest();
        BillingResult result = VisitTotalCalculator.Calculate(request);

        string text = VisitReport.TextOf(request, result);

        Assert.Contains("Разом: 1292.70", text, StringComparison.Ordinal);
    }

    /// <summary>Друк пише в переданий потік, тому його можна перевірити.</summary>
    [Fact]
    public void Print_WritesReportToOutput()
    {
        using StringWriter writer = new();
        VisitReportPrinter printer = new(writer);

        printer.Print("Разом: 10.00");

        Assert.Contains("10.00", writer.ToString(), StringComparison.Ordinal);
    }

    private static BillingRequest BuildSampleRequest() => new(
        VisitId: 1,
        Patient: new PatientInfo("Іваненко", "i@ex.com", true),
        Lines: new List<ServiceLine>
        {
            new() { Code = "A1", Quantity = 12, UnitPrice = 100m },
            new() { Code = "B2", Quantity = 1, UnitPrice = 250m },
        },
        CreatedAt: _tuesday,
        PromoCode: null,
        Status: BillingStatus.Scheduled,
        RegistrationFee: 60m);
}
