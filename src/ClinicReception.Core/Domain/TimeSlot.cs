namespace ClinicReception.Core.Domain;

/// <summary>Часовий слот. Початок входить у слот, кінець - ні.</summary>
public sealed record TimeSlot
{
    /// <summary>Створює слот.</summary>
    /// <param name="start">Початок.</param>
    /// <param name="length">Тривалість, більша за нуль.</param>
    public TimeSlot(DateTimeOffset start, TimeSpan length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(length, TimeSpan.Zero);
        Start = start;
        Length = length;
    }

    /// <summary>Початок.</summary>
    public DateTimeOffset Start { get; }

    /// <summary>Тривалість.</summary>
    public TimeSpan Length { get; }

    /// <summary>Кінець.</summary>
    public DateTimeOffset End => Start + Length;

    /// <summary>Чи мають два слоти спільний час.</summary>
    /// <param name="other">Другий слот.</param>
    /// <returns>true, якщо перетинаються.</returns>
    public bool Overlaps(TimeSlot other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Start < other.End && other.Start < End;
    }
}
