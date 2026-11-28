namespace ClinicReception.Core.Domain;

/// <summary>Профільне правило: вільний слот лікаря без перетину прийомів.</summary>
public sealed class FreeSlotFinder
{
    /// <summary>Створює добір для робочих годин.</summary>
    /// <param name="hours">Робочі години.</param>
    public FreeSlotFinder(WorkingHours hours)
    {
        ArgumentNullException.ThrowIfNull(hours);
        Hours = hours;
    }

    /// <summary>Робочі години.</summary>
    public WorkingHours Hours { get; }

    /// <summary>Чи можна записати на цей час.</summary>
    /// <param name="candidate">Час.</param>
    /// <param name="doctorAppointments">Записи лікаря.</param>
    /// <param name="now">Поточний час.</param>
    /// <returns>true, якщо час у майбутньому, в робочих годинах і не зайнятий.</returns>
    public bool IsFree(
        TimeSlot candidate,
        IEnumerable<Appointment> doctorAppointments,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(doctorAppointments);
        return candidate.Start > now
            && Hours.Contains(candidate)
            && !doctorAppointments.Any(a => a.Occupies(candidate));
    }

    /// <summary>Усі вільні слоти дня.</summary>
    /// <param name="date">День.</param>
    /// <param name="zone">Часовий пояс клініки.</param>
    /// <param name="doctorAppointments">Записи лікаря.</param>
    /// <param name="now">Поточний час.</param>
    /// <returns>Слоти за зростанням часу.</returns>
    // TODO TD-02: вихідні та свята не враховані.
    public IReadOnlyList<TimeSlot> FreeSlots(
        DateOnly date,
        TimeZoneInfo zone,
        IReadOnlyCollection<Appointment> doctorAppointments,
        DateTimeOffset now) =>
        Hours.SlotsOn(date, zone).Where(slot => IsFree(slot, doctorAppointments, now)).ToList();
}
