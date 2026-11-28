using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

public class QueryServiceTests
{
    private readonly FakeAppointmentRepository _repository = new();
    private readonly QueryService _service;

    public QueryServiceTests()
    {
        _service = new QueryService(
            new ClinicData(_repository, new FakeDirectory()),
            WorkingHours.Standard,
            new FixedClock(Sample.Morning));
    }

    [Fact]
    public void Search_NoMatches_ReturnsEmpty()
    {
        Assert.Empty(_service.ByPatient(1));
    }

    [Fact]
    public void Search_ByPatient_ReturnsOrderedByTime()
    {
        _repository.Add(Sample.Appointment(14, 1));
        _repository.Add(Sample.Appointment(9, 2));

        var found = _service.ByPatient(1);

        Assert.Equal([2, 1], found.Select(a => a.Id));
    }

    [Fact]
    public void Search_ByDoctorOtherDay_ReturnsEmpty()
    {
        _repository.Add(Sample.Appointment());

        Assert.Empty(_service.ByDoctorDay("D-01", Sample.Day.AddDays(1)));
        Assert.Single(_service.ByDoctorDay("D-01", Sample.Day));
    }

    [Fact]
    public void Load_NoAppointments_IsZero()
    {
        var load = _service.LoadOf("D-01", Sample.Day).Value!;

        Assert.Equal(0, load.Percent);
        Assert.Equal(16, load.FreeCount);
        Assert.Empty(load.Busy);
    }

    [Fact]
    public void Load_CancelledNotCounted()
    {
        _repository.Add(Sample.In(VisitStatus.Cancelled));
        _repository.Add(Sample.Appointment(11, 2));
        _repository.Add(Sample.Appointment(12, 3));

        var load = _service.LoadOf("D-01", Sample.Day).Value!;

        Assert.Equal(2, load.Busy.Count);
        Assert.Equal(14, load.FreeCount);
        Assert.Equal(13, load.Percent);
    }

    [Fact]
    public void Load_UnknownDoctor_ReturnsFailure()
    {
        Assert.False(_service.LoadOf("D-99", Sample.Day).IsSuccess);
    }
}
