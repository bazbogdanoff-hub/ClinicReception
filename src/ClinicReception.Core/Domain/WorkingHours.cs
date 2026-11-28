namespace ClinicReception.Core.Domain;

/// <summary>Робочі години лікаря і довжина одного прийому.</summary>
public sealed record WorkingHours
{
    private const int OpeningHour = 9;

    private const int ClosingHour = 18;

    private const int SlotMinutes = 30;

    /// <summary>Створює робочі години.</summary>
    /// <param name="opens">Початок прийому.</param>
    /// <param name="closes">Кінець прийому.</param>
    /// <param name="slotLength">Довжина слоту.</param>
    public WorkingHours(TimeOnly opens, TimeOnly closes, TimeSpan slotLength)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(closes, opens);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(slotLength, TimeSpan.Zero);
        Opens = opens;
        Closes = closes;
        SlotLength = slotLength;
    }

    /// <summary>Звичайний день клініки: 09:00-17:00 по 30 хвилин.</summary>
    public static WorkingHours Standard { get; } = new(
        new TimeOnly(OpeningHour, 0),
        new TimeOnly(ClosingHour, 0),
        TimeSpan.FromMinutes(SlotMinutes));

    /// <summary>Початок прийому.</summary>
    public TimeOnly Opens { get; }

    /// <summary>Кінець прийому.</summary>
    public TimeOnly Closes { get; }

    /// <summary>Довжина слоту.</summary>
    public TimeSpan SlotLength { get; }

    /// <summary>Чи вміщується слот у робочі години.</summary>
    /// <param name="slot">Слот.</param>
    /// <returns>true, якщо вміщується.</returns>
    public bool Contains(TimeSlot slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        TimeSpan start = slot.Start.TimeOfDay;
        return start >= Opens.ToTimeSpan() && start + slot.Length <= Closes.ToTimeSpan();
    }

    /// <summary>Усі слоти дня з кроком у довжину слоту.</summary>
    /// <param name="date">День.</param>
    /// <param name="zone">Часовий пояс клініки.</param>
    /// <returns>Слоти за зростанням часу.</returns>
    public IReadOnlyList<TimeSlot> SlotsOn(DateOnly date, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        var slots = new List<TimeSlot>();
        DateTime closing = date.ToDateTime(Closes);
        for (DateTime t = date.ToDateTime(Opens); t + SlotLength <= closing; t += SlotLength)
        {
            slots.Add(new TimeSlot(new DateTimeOffset(t, zone.GetUtcOffset(t)), SlotLength));
        }

        return slots;
    }
}
