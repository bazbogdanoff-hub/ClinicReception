using ClinicReception.Core.Data;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Notifications;
using ClinicReception.Core.Pricing;
using ClinicReception.Core.Reporting;
using ClinicReception.Core.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace ClinicReception.Tests;

/// <summary>Життя запису: підтвердження, скасування, архів і CSV.</summary>
public class AppointmentLifecycleTests
{
    private static readonly DateTimeOffset _time = new(2026, 3, 12, 10, 0, 0, TimeSpan.Zero);

    /// <summary>Підтверджений запис можна провести.</summary>
    [Fact]
    public void Complete_Confirmed_BecomesCompleted()
    {
        Appointment appointment = Confirmed();

        appointment.Complete();

        Assert.Equal(VisitStatus.Completed, appointment.Status);
    }

    /// <summary>Неявку не поставити, поки час прийому не настав.</summary>
    [Fact]
    public void MarkNoShow_OnlyAfterVisitTime()
    {
        Appointment appointment = Confirmed();

        Assert.Throws<InvalidOperationException>(
            () => appointment.MarkNoShow(_time.AddHours(-1)));
        appointment.MarkNoShow(_time.AddHours(1));

        Assert.Equal(VisitStatus.NoShow, appointment.Status);
    }

    /// <summary>В архів ідуть тільки закриті записи.</summary>
    [Fact]
    public void Archive_OnlyFinishedAppointment()
    {
        Appointment appointment = Confirmed();
        var date = new DateOnly(2026, 3, 13);

        Assert.Throws<InvalidOperationException>(
            () => new ArchivedAppointment(appointment, date));
        appointment.Cancel(_time.AddDays(-1));
        var archived = new ArchivedAppointment(appointment, date);

        Assert.Equal(VisitStatus.Cancelled, archived.Status);
        Assert.Single(archived.Lines);
    }

    /// <summary>Сервіс підтверджує запис і віддає його в CSV.</summary>
    [Fact]
    public void Confirm_ThenCsv_ShowsConfirmedRow()
    {
        var repository = new InMemoryAppointmentRepository();
        var service = new AppointmentService(
            repository,
            new RegularPricingPolicy(),
            new TextWriterNotifier(TextWriter.Null),
            NullLogger<AppointmentService>.Instance);
        var appointment = new Appointment(1, 1, "D-01", _time);
        appointment.AddItem(new VisitItem("SRV-1", 1, 100m));
        service.Place(appointment);

        service.Confirm(1);
        string csv = AppointmentCsvReport.BuildCsv(repository.GetAll(), service.TotalOf);

        Assert.Same(appointment, service.Load(1));
        Assert.Contains("1;100.00;Confirmed", csv, StringComparison.Ordinal);
    }

    /// <summary>Лікаря чи пацієнта з поганими даними не створити.</summary>
    [Fact]
    public void DoctorAndPatient_RejectBadData()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Doctor("D-01", "Петренко", "терапевт", -1m));
        Assert.Throws<ArgumentException>(() => new Patient(1, "Іваненко", "no-mail"));
        Assert.Equal("D-01", new Doctor("D-01", "Петренко", "терапевт", 300m).Code);
        Assert.Equal(1, new Patient(1, "Іваненко", "i@ex.com").Id);
    }

    private static Appointment Confirmed()
    {
        var appointment = new Appointment(1, 1, "D-01", _time);
        appointment.AddItem(new VisitItem("SRV-1", 1, 100m));
        appointment.Confirm();
        return appointment;
    }
}
