using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

public class AppointmentTests
{
    [Fact]
    public void Confirm_WithItems_BecomesConfirmed()
    {
        var appointment = Sample.In(VisitStatus.Scheduled);

        appointment.Confirm();

        Assert.Equal(VisitStatus.Confirmed, appointment.Status);
    }

    [Fact]
    public void Confirm_NoItems_ThrowsDomainRule()
    {
        var error = Assert.Throws<DomainRuleException>(Sample.Appointment().Confirm);

        Assert.Equal("appointment.empty", error.Rule);
    }

    [Fact]
    public void Complete_Confirmed_BecomesCompleted()
    {
        var appointment = Sample.In(VisitStatus.Confirmed);

        appointment.Complete();

        Assert.Equal(VisitStatus.Completed, appointment.Status);
    }

    [Theory]
    [InlineData(VisitStatus.Scheduled)]
    [InlineData(VisitStatus.Completed)]
    [InlineData(VisitStatus.Cancelled)]
    [InlineData(VisitStatus.NoShow)]
    public void Complete_NotConfirmed_ThrowsDomainRule(VisitStatus status)
    {
        Assert.Throws<DomainRuleException>(Sample.In(status).Complete);
    }

    [Fact]
    public void Cancel_ConfirmedAfterVisitTime_ThrowsDomainRule()
    {
        var appointment = Sample.In(VisitStatus.Confirmed);

        Assert.Throws<DomainRuleException>(() => appointment.Cancel("пізно", Sample.At(11, 0)));
    }

    [Fact]
    public void Cancel_Scheduled_KeepsReason()
    {
        var appointment = Sample.In(VisitStatus.Scheduled);

        appointment.Cancel("захворів", Sample.Morning);

        Assert.Equal("захворів", appointment.CancelReason);
    }

    [Theory]
    [InlineData(VisitStatus.Completed)]
    [InlineData(VisitStatus.Cancelled)]
    [InlineData(VisitStatus.NoShow)]
    public void Reschedule_ClosedStatus_ThrowsDomainRule(VisitStatus status)
    {
        var appointment = Sample.In(status);

        Assert.Throws<DomainRuleException>(
            () => appointment.Reschedule(Sample.Slot(12, 0), Sample.Morning));
    }

    [Fact]
    public void MarkNoShow_BeforeVisit_ThrowsDomainRule()
    {
        var appointment = Sample.In(VisitStatus.Confirmed);

        Assert.Throws<DomainRuleException>(() => appointment.MarkNoShow(Sample.Morning));
    }

    [Fact]
    public void MarkNoShow_AfterStart_BecomesNoShow()
    {
        var appointment = Sample.In(VisitStatus.Confirmed);

        appointment.MarkNoShow(Sample.At(10, 0));

        Assert.Equal(VisitStatus.NoShow, appointment.Status);
    }

    [Fact]
    public void AddItem_Confirmed_ThrowsDomainRule()
    {
        var appointment = Sample.In(VisitStatus.Confirmed);

        Assert.Throws<DomainRuleException>(() => appointment.AddItem(new VisitItem("X", 1, 1m)));
    }

    [Theory]
    [InlineData(0, 1, "D-01")]
    [InlineData(1, 0, "D-01")]
    [InlineData(1, 1, " ")]
    public void Constructor_BadValue_Throws(int id, int patientId, string doctor)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new Appointment(id, patientId, doctor, Sample.Slot(10, 0)));
    }
}
