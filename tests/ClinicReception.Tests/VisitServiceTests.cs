using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;
using Microsoft.Extensions.Logging.Abstractions;

namespace ClinicReception.Tests;

public class VisitServiceTests
{
    private readonly FakeAppointmentRepository _repository = new();
    private readonly VisitService _service;

    public VisitServiceTests()
    {
        _repository.Add(Sample.Appointment());
        _repository.GetById(1)!.AddItem(new VisitItem("CONS", 1, 400m));
        _service = new VisitService(
            _repository,
            new FixedClock(Sample.Morning),
            NullLogger<VisitService>.Instance);
    }

    [Fact]
    public void Confirm_Then_Complete_SavesBoth()
    {
        _service.Confirm(1);

        var result = _service.Complete(1);

        Assert.Equal(VisitStatus.Completed, result.Value!.Status);
        Assert.Equal(2, _repository.SaveCalls);
    }

    [Fact]
    public void Cancel_Twice_ThrowsDomainRule()
    {
        _service.Cancel(1, "захворів");

        var error = Assert.Throws<DomainRuleException>(() => _service.Cancel(1, "ще раз"));

        Assert.Equal("appointment.cancellable", error.Rule);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Cancel_BlankReason_ReturnsFailure(string? reason)
    {
        Assert.False(_service.Cancel(1, reason!).IsSuccess);
        Assert.Equal(VisitStatus.Scheduled, _repository.GetById(1)!.Status);
    }

    [Fact]
    public void Confirm_UnknownId_ReturnsFailure()
    {
        Assert.False(_service.Confirm(50).IsSuccess);
        Assert.Equal(0, _repository.SaveCalls);
    }

    [Fact]
    public void AddItem_Scheduled_AddsLine()
    {
        var result = _service.AddItem(1, new VisitItem("SRV-2", 2, 100m));

        Assert.Equal(2, result.Value!.Items.Count);
    }

    [Fact]
    public void MarkNoShow_BeforeVisit_ThrowsDomainRule()
    {
        _service.Confirm(1);

        Assert.Throws<DomainRuleException>(() => _service.MarkNoShow(1));
    }
}
