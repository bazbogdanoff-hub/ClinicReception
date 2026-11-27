namespace ClinicReception.Tests;

/// <summary>Годинник, який завжди показує той самий час.</summary>
internal sealed class FixedClock : TimeProvider
{
    private readonly DateTimeOffset _now;

    /// <summary>Запам'ятовує, який час показувати.</summary>
    /// <param name="now">Час.</param>
    public FixedClock(DateTimeOffset now) => _now = now;

    /// <inheritdoc />
    public override DateTimeOffset GetUtcNow() => _now;
}
