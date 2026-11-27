using ClinicReception.Core.Data;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Errors;
using ClinicReception.Core.Notifications;
using ClinicReception.Core.Pricing;
using ClinicReception.Core.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace ClinicReception.Tests;

/// <summary>Інваріанти позиції та запису і розрахунок із переданою політикою.</summary>
public class DomainInvariantTests
{
    /// <summary>Позицію з нульовою кількістю створити не можна.</summary>
    [Fact]
    public void VisitItem_ZeroQuantity_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new VisitItem("SRV-1", 0, 100m));
    }

    /// <summary>До підтвердженого запису позиції не додаються.</summary>
    [Fact]
    public void AddItem_AfterConfirm_ThrowsInvalidOperation()
    {
        Appointment appointment = NewAppointment();
        appointment.AddItem(new VisitItem("SRV-1", 1, 100m));
        appointment.Confirm();

        Assert.Throws<InvalidOperationException>(
            () => appointment.AddItem(new VisitItem("SRV-2", 1, 100m)));
        Assert.Single(appointment.Items);
    }

    /// <summary>Сума 2 по 100 зі знижкою 10 % дорівнює 180.</summary>
    [Fact]
    public void TotalOf_TenPercentPolicy_ReturnsDiscountedSum()
    {
        var service = new AppointmentService(
            new InMemoryAppointmentRepository(),
            new DiscountPricingPolicy(0.10m),
            new TextWriterNotifier(TextWriter.Null),
            NullLogger<AppointmentService>.Instance);
        Appointment appointment = NewAppointment();
        appointment.AddItem(new VisitItem("SRV-1", 2, 100m));

        Assert.Equal(180m, service.TotalOf(appointment));
    }

    /// <summary>Порожній запис не підтверджується, виняток називає правило.</summary>
    [Fact]
    public void Confirm_NoItems_ThrowsDomainRule()
    {
        var repository = new InMemoryAppointmentRepository();
        repository.Add(NewAppointment());
        var service = new AppointmentService(
            repository,
            new RegularPricingPolicy(),
            new TextWriterNotifier(TextWriter.Null),
            NullLogger<AppointmentService>.Instance);

        var error = Assert.Throws<DomainRuleException>(() => service.Confirm(1));

        Assert.Equal("appointment.empty", error.Rule);
    }

    /// <summary>Скасований запис вдруге не скасовується, першопричина збережена.</summary>
    [Fact]
    public void Cancel_Twice_ThrowsDomainRuleWithCause()
    {
        var repository = new InMemoryAppointmentRepository();
        repository.Add(NewAppointment());
        var service = new AppointmentService(
            repository,
            new RegularPricingPolicy(),
            new TextWriterNotifier(TextWriter.Null),
            NullLogger<AppointmentService>.Instance);
        service.Cancel(1, "пацієнт захворів");

        var error = Assert.Throws<DomainRuleException>(() => service.Cancel(1, "ще раз"));

        Assert.Equal("appointment.cancellable", error.Rule);
        Assert.IsType<InvalidOperationException>(error.InnerException);
    }

    private static Appointment NewAppointment() =>
        new(1, 1, "D-01", new DateTimeOffset(2026, 3, 12, 10, 0, 0, TimeSpan.Zero));
}
