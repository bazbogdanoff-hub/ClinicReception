using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;
using Microsoft.Extensions.Logging.Abstractions;

namespace ClinicReception.Tests;

public class BookingServiceTests
{
    private readonly FakeAppointmentRepository _repository = new();
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _service = new BookingService(
            new ClinicData(_repository, new FakeDirectory()),
            new FreeSlotFinder(WorkingHours.Standard),
            new FixedClock(Sample.Morning),
            NullLogger<BookingService>.Instance);
    }

    private Result<Appointment> Book(int hour, int patient = 1) =>
        _service.Book(new BookingRequest(patient, "D-01", Sample.At(hour, 0)));

    [Fact]
    public void Book_FreeSlot_CreatesScheduled()
    {
        var result = Book(10);

        Assert.Equal(VisitStatus.Scheduled, result.Value!.Status);
        Assert.Equal(400m, result.Value.Items[0].UnitPrice);
        Assert.Equal(1, _repository.SaveCalls);
    }

    [Fact]
    public void Book_BusySlot_Throws()
    {
        Book(10);

        var error = Assert.Throws<DomainRuleException>(() => Book(10, 2));

        Assert.Equal("slot.busy", error.Rule);
        Assert.Single(_repository.GetAll());
    }

    [Fact]
    public void Book_SecondAppointment_GetsNextId()
    {
        Book(10);

        Assert.Equal(2, Book(11).Value!.Id);
    }

    [Theory]
    [InlineData(99, "D-01")]
    [InlineData(1, "D-99")]
    [InlineData(1, "")]
    public void Book_UnknownReference_ReturnsFailure(int patient, string doctor)
    {
        var result = _service.Book(new BookingRequest(patient, doctor, Sample.At(10, 0)));

        Assert.False(result.IsSuccess);
        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void FreeSlots_UnknownDoctor_ReturnsFailure()
    {
        Assert.False(_service.FreeSlots("D-99", Sample.Day).IsSuccess);
    }

    [Fact]
    public void FreeSlots_AfterBooking_HidesBusyTime()
    {
        Book(10);

        var free = _service.FreeSlots("D-01", Sample.Day).Value!;

        Assert.DoesNotContain(free, slot => slot.Start == Sample.At(10, 0));
    }

    [Fact]
    public void Reschedule_FreeSlot_MovesAndNeedsConfirm()
    {
        var appointment = Book(10).Value!;
        appointment.Confirm();

        _service.Reschedule(appointment.Id, Sample.At(12, 0));

        Assert.Equal(Sample.At(12, 0), appointment.Slot.Start);
        Assert.Equal(VisitStatus.Scheduled, appointment.Status);
    }

    [Fact]
    public void Reschedule_Cancelled_Throws()
    {
        var appointment = Book(10).Value!;
        appointment.Cancel("захворів", Sample.Morning);

        Assert.Throws<DomainRuleException>(
            () => _service.Reschedule(appointment.Id, Sample.At(12, 0)));
    }

    [Fact]
    public void Reschedule_BusySlot_KeepsOldTime()
    {
        var first = Book(10).Value!;
        Book(11);

        Assert.Throws<DomainRuleException>(
            () => _service.Reschedule(first.Id, Sample.At(11, 0)));
        Assert.Equal(Sample.At(10, 0), first.Slot.Start);
    }

    [Fact]
    public void Reschedule_UnknownId_ReturnsFailure()
    {
        Assert.False(_service.Reschedule(77, Sample.At(12, 0)).IsSuccess);
    }
}
