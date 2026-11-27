using System.Globalization;
using ClinicReception.Legacy;

namespace ClinicReception.Legacy.Tests;

// Характеризаційні тести: фіксують поточну поведінку, а не «правильну».
public class LegacyCharacterizationTests
{
    public LegacyCharacterizationTests()
    {
        // Формат чисел залежить від культури середовища, тому фіксуємо її явно.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    }

    private static List<VisitLine> TwoLines() => new()
    {
        new VisitLine { Code = "A-1", Qty = 2, Price = 150m },
        new VisitLine { Code = "B-2", Qty = 1, Price = 400m },
    };

    private static List<VisitLine> OneLine(decimal price) => new()
    {
        new VisitLine { Code = "C-3", Qty = 1, Price = price },
    };

    private static string Run(
        LegacyAppointmentProcessor sut,
        List<VisitLine>? items,
        string state,
        string? mail,
        string kind = "regular",
        bool sendMail = false) =>
        sut.Handle(1001, 7, "Іван", mail, kind, 0, items, state, "UAH",
            new DateTime(2026, 3, 1), sendMail);

    [Theory]
    [InlineData(null, "new", "a@b.c", "ERR: null")]
    [InlineData("empty", "new", "a@b.c", "ERR: empty")]
    [InlineData("two", "draft", "a@b.c", "ERR: state")]
    [InlineData("two", "new", "no-mail", "ERR: mail")]
    [InlineData("two", "draft", "no-mail", "ERR: state")]
    public void Handle_BadInput_ReturnsErrorCode(
        string? kindOfItems, string state, string mail, string expected)
    {
        var items = kindOfItems switch
        {
            "two" => TwoLines(),
            "empty" => new List<VisitLine>(),
            _ => null,
        };
        var sut = new LegacyAppointmentProcessor();

        var actual = Run(sut, items, state, mail);

        Assert.Equal(expected, actual);
        Assert.Equal("", sut.DumpLog());
    }

    [Fact]
    public void Handle_VipAppointment_ReturnsExactReport()
    {
        var sut = new LegacyAppointmentProcessor();

        var report = Run(sut, TwoLines(), "new", "a@b.c", "vip");

        var expected =
            "Документ #1001\n" +
            "Клієнт: Іван\n" +
            "A-1 x2 = 300.00 UAH\n" +
            "B-2 x1 = 400.00 UAH\n" +
            "Знижка: 105.00 UAH\n" +
            "Доставка: 60.00 UAH\n" +
            "Разом: 655.00 UAH\n";
        Assert.Equal(expected, report);
    }

    [Theory]
    [InlineData("regular", 0, 760)]
    [InlineData("vip", 0, 655)]
    [InlineData("staff", 0, 550)]
    [InlineData("regular", 11, 725)]
    public void Preview_ByKind_ReturnsTotal(string kind, int done, decimal expected)
    {
        var sut = new LegacyAppointmentProcessor();

        var total = sut.Preview(kind, done, TwoLines());

        Assert.Equal(expected, total);
    }

    [Fact]
    public void Preview_ExactlyFreeShippingBorder_HasNoShipping()
    {
        var sut = new LegacyAppointmentProcessor();

        Assert.Equal(1000m, sut.Preview("regular", 0, OneLine(1000m)));
    }

    [Fact]
    public void Preview_BigVipSum_DiscountIsCapped()
    {
        var sut = new LegacyAppointmentProcessor();

        Assert.Equal(9500m, sut.Preview("vip", 0, OneLine(10000m)));
    }

    [Fact]
    public void Handle_PaidWithMail_WritesLog()
    {
        var sut = new LegacyAppointmentProcessor();

        Run(sut, TwoLines(), "paid", "a@b.c", sendMail: true);

        Assert.Equal("ok 1001\nmail -> a@b.c\n", sut.DumpLog());
    }

    [Fact]
    public void DescribeClient_Vip_BuildsCaption()
    {
        var patient = new Patient
        {
            Name = " іван ",
            Email = "IVAN@MAIL.COM",
            Kind = "vip",
            DoneCount = 12,
            SinceUtc = new DateTime(2020, 1, 1),
        };

        // Метод залежить від системного годинника, тому очікування обчислюється.
        var years = DateTime.Now.Year - 2020;
        var expected = "ІВАН [VIP] [ЛОЯЛЬНИЙ] <ivan@mail.com> стаж " + years;

        Assert.Equal(expected, new LegacyAppointmentProcessor().DescribeClient(patient));
    }
}
