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
        AppointmentState state,
        string mail,
        PatientKind kind = PatientKind.Regular,
        bool sendMail = false) =>
        sut.Handle(new AppointmentRequest(
            1001,
            new Patient { Id = 7, Name = "Іван", Email = mail, Kind = kind },
            items,
            state,
            "UAH",
            sendMail));

    [Theory]
    [InlineData(null, AppointmentState.New, "a@b.c", "ERR: null")]
    [InlineData("empty", AppointmentState.New, "a@b.c", "ERR: empty")]
    [InlineData("two", AppointmentState.Draft, "a@b.c", "ERR: state")]
    [InlineData("two", AppointmentState.New, "no-mail", "ERR: mail")]
    [InlineData("two", AppointmentState.Draft, "no-mail", "ERR: state")]
    public void Handle_BadInput_ReturnsErrorCode(
        string? kindOfItems, AppointmentState state, string mail, string expected)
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

        var report = Run(sut, TwoLines(), AppointmentState.New, "a@b.c", PatientKind.Vip);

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
    [InlineData(PatientKind.Regular, 0, 760)]
    [InlineData(PatientKind.Vip, 0, 655)]
    [InlineData(PatientKind.Staff, 0, 550)]
    [InlineData(PatientKind.Regular, 11, 725)]
    public void Preview_ByKind_ReturnsTotal(PatientKind kind, int done, decimal expected)
    {
        var sut = new LegacyAppointmentProcessor();

        var total = sut.Preview(kind, done, TwoLines());

        Assert.Equal(expected, total);
    }

    [Fact]
    public void Preview_ExactlyFreeShippingBorder_HasNoShipping()
    {
        var sut = new LegacyAppointmentProcessor();

        Assert.Equal(1000m, sut.Preview(PatientKind.Regular, 0, OneLine(1000m)));
    }

    [Fact]
    public void Preview_BigVipSum_DiscountIsCapped()
    {
        var sut = new LegacyAppointmentProcessor();

        Assert.Equal(9500m, sut.Preview(PatientKind.Vip, 0, OneLine(10000m)));
    }

    [Fact]
    public void Handle_PaidWithMail_WritesLog()
    {
        var sut = new LegacyAppointmentProcessor();

        Run(sut, TwoLines(), AppointmentState.Paid, "a@b.c", sendMail: true);

        Assert.Equal("ok 1001\nmail -> a@b.c\n", sut.DumpLog());
    }

    [Fact]
    public void DescribeClient_Vip_BuildsCaption()
    {
        var patient = new Patient
        {
            Name = " іван ",
            Email = "IVAN@MAIL.COM",
            Kind = PatientKind.Vip,
            DoneCount = 12,
            SinceUtc = new DateTime(2020, 1, 1),
        };

        // Метод залежить від системного годинника, тому очікування обчислюється.
        var years = DateTime.Now.Year - 2020;
        var expected = "ІВАН [VIP] [ЛОЯЛЬНИЙ] <ivan@mail.com> стаж " + years;

        Assert.Equal(expected, new LegacyAppointmentProcessor().DescribeClient(patient));
    }
}
