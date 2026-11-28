using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

public class TimeSlotTests
{
    private static readonly DateOnly _day = new(2030, 6, 3);

    [Fact]
    public void SlotsOn_StandardDay_GivesSixteenSlotsFromNine()
    {
        var slots = WorkingHours.Standard.SlotsOn(_day, TimeZoneInfo.Utc);

        Assert.Equal(16, slots.Count);
        Assert.Equal(new TimeSpan(9, 0, 0), slots[0].Start.TimeOfDay);
        Assert.Equal(new TimeSpan(17, 0, 0), slots[^1].End.TimeOfDay);
    }

    [Fact]
    public void Constructor_ZeroLength_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TimeSlot(DateTimeOffset.UnixEpoch, TimeSpan.Zero));
    }
}
