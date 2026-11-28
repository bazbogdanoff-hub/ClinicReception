using ClinicReception.Core.Domain;
using ClinicReception.Core.Errors;
using ClinicReception.Core.Notifications;
using ClinicReception.Core.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace ClinicReception.Tests;

/// <summary>Тести сервісу записів без справжнього сховища й цін.</summary>
public class AppointmentServiceTests
{
    /// <summary>Дві позиції по 25 грн від стаба дають 50 грн.</summary>
    [Fact]
    public void TotalOf_TwoLines_SumsPricesFromPolicy()
    {
        // Arrange
        AppointmentService service = NewService(new FakeAppointmentRepository(), price: 25m);
        Appointment appointment = NewAppointment();
        appointment.AddItem(new VisitItem("SRV-1", 2, 10m));
        appointment.AddItem(new VisitItem("SRV-2", 1, 30m));

        // Act
        decimal actual = service.TotalOf(appointment);

        // Assert
        Assert.Equal(50m, actual);
    }

    /// <summary>Новий запис потрапляє у сховище, і лише один раз.</summary>
    [Fact]
    public void Place_NewAppointment_StoresItOnce()
    {
        // Arrange
        var repository = new FakeAppointmentRepository();
        AppointmentService service = NewService(repository, price: 1m);
        Appointment appointment = NewAppointment();

        // Act
        service.Place(appointment);

        // Assert
        Assert.Same(appointment, repository.GetById(1));
        Assert.Equal(1, repository.AddCalls);
    }

    /// <summary>Для номера, якого немає, сервіс каже, яке правило порушено.</summary>
    [Fact]
    public void AddItem_UnknownId_ThrowsDomainRule()
    {
        // Arrange
        AppointmentService service = NewService(new FakeAppointmentRepository(), price: 1m);

        // Act
        Action act = () => service.AddItem(404, new VisitItem("SRV-1", 1, 5m));

        // Assert
        var error = Assert.Throws<DomainRuleException>(act);
        Assert.Equal("appointment.exists", error.Rule);
    }

    /// <summary>До вже підтвердженого запису послугу не додати.</summary>
    [Fact]
    public void AddItem_ConfirmedAppointment_ThrowsDomainRule()
    {
        // Arrange
        var repository = new FakeAppointmentRepository();
        AppointmentService service = NewService(repository, price: 1m);
        Appointment appointment = NewAppointment();
        appointment.AddItem(new VisitItem("SRV-1", 1, 5m));
        appointment.Confirm();
        repository.Add(appointment);

        // Act
        Action act = () => service.AddItem(1, new VisitItem("SRV-2", 1, 5m));

        // Assert
        var error = Assert.Throws<DomainRuleException>(act);
        Assert.Equal("appointment.editable", error.Rule);
    }

    /// <summary>Коли час прийому настав, підтверджений запис уже не скасувати.</summary>
    [Fact]
    public void Cancel_ConfirmedAfterVisitTime_ThrowsDomainRule()
    {
        // Arrange
        var repository = new FakeAppointmentRepository();
        Appointment appointment = NewAppointment();
        appointment.AddItem(new VisitItem("SRV-1", 1, 5m));
        appointment.Confirm();
        repository.Add(appointment);
        var service = new AppointmentService(
            repository,
            new StubPricingPolicy(1m),
            new TextWriterNotifier(TextWriter.Null),
            NullLogger<AppointmentService>.Instance,
            new FixedClock(appointment.ScheduledAt));

        // Act
        Action act = () => service.Cancel(1, "запізно");

        // Assert
        var error = Assert.Throws<DomainRuleException>(act);
        Assert.Equal("appointment.cancellable", error.Rule);
    }

    private static AppointmentService NewService(
        FakeAppointmentRepository repository,
        decimal price) =>
        new(
            repository,
            new StubPricingPolicy(price),
            new TextWriterNotifier(TextWriter.Null),
            NullLogger<AppointmentService>.Instance);

    private static Appointment NewAppointment() =>
        new(1, 1, "D-01", new DateTimeOffset(2026, 3, 12, 10, 0, 0, TimeSpan.Zero));
}
