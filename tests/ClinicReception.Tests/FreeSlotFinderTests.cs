using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

public class FreeSlotFinderTests
{
    private static readonly FreeSlotFinder _finder = new(WorkingHours.Standard);

    // Таблиця рішень зі специфікації: наявний запис 10:00-10:30.
    [Theory]
    [InlineData(9, 30, 30, true)]
    [InlineData(10, 30, 30, true)]
    [InlineData(10, 0, 30, false)]
    [InlineData(9, 45, 30, false)]
    [InlineData(10, 15, 30, false)]
    [InlineData(9, 30, 90, false)]
    [InlineData(8, 30, 30, false)]
    [InlineData(16, 45, 30, false)]
    public void IsFree_NextToBusyTen_FollowsDecisionTable(
        int hour, int minute, int length, bool expected)
    {
        var busy = new[] { Sample.Appointment() };

        bool free = _finder.IsFree(Sample.Slot(hour, minute, length), busy, Sample.Morning);

        Assert.Equal(expected, free);
    }

    [Fact]
    public void IsFree_CancelledAppointment_SlotIsFree()
    {
        var busy = new[] { Sample.In(VisitStatus.Cancelled) };

        Assert.True(_finder.IsFree(Sample.Slot(10, 0), busy, Sample.Morning));
    }

    [Theory]
    [InlineData(VisitStatus.Completed)]
    [InlineData(VisitStatus.NoShow)]
    public void IsFree_SpentTime_SlotStaysBusy(VisitStatus status)
    {
        var busy = new[] { Sample.In(status) };

        Assert.False(_finder.IsFree(Sample.Slot(10, 0), busy, Sample.Morning));
    }

    [Theory]
    [InlineData(11, 0)]
    [InlineData(12, 0)]
    public void IsFree_StartNotInFuture_ReturnsFalse(int nowHour, int nowMinute)
    {
        DateTimeOffset now = Sample.At(nowHour, nowMinute);

        Assert.False(_finder.IsFree(Sample.Slot(11, 0), [], now));
    }

    [Theory]
    [InlineData(9, 0, true)]
    [InlineData(16, 30, true)]
    [InlineData(17, 0, false)]
    public void IsFree_EdgesOfWorkingDay_RespectsHours(int hour, int minute, bool expected)
    {
        Assert.Equal(expected, _finder.IsFree(Sample.Slot(hour, minute), [], Sample.Morning));
    }

    [Fact]
    public void FreeSlots_OneBusy_ReturnsFifteenInOrder()
    {
        var busy = new[] { Sample.Appointment() };

        var free = _finder.FreeSlots(Sample.Day, TimeZoneInfo.Utc, busy, Sample.Morning);

        Assert.Equal(15, free.Count);
        Assert.Equal(Sample.At(9, 0), free[0].Start);
        Assert.DoesNotContain(free, slot => slot.Start == Sample.At(10, 0));
    }
}
