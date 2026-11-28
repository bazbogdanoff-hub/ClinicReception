using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Application;

/// <summary>Пошук записів (UC-05) і звіт про завантаження (UC-06).</summary>
public sealed class QueryService
{
    private const int FullPercent = 100;

    private readonly ClinicData _data;

    private readonly WorkingHours _hours;

    private readonly TimeProvider _clock;

    /// <summary>Створює сервіс.</summary>
    /// <param name="data">Дані клініки.</param>
    /// <param name="hours">Робочі години.</param>
    /// <param name="clock">Годинник.</param>
    public QueryService(ClinicData data, WorkingHours hours, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(hours);
        ArgumentNullException.ThrowIfNull(clock);
        _data = data;
        _hours = hours;
        _clock = clock;
    }

    /// <summary>Записи пацієнта за часом.</summary>
    /// <param name="patientId">Номер пацієнта.</param>
    /// <returns>Список, можливо порожній.</returns>
    public IReadOnlyList<Appointment> ByPatient(int patientId) =>
        _data.Appointments.GetAll()
            .Where(a => a.PatientId == patientId)
            .OrderBy(a => a.Slot.Start)
            .ToList();

    /// <summary>Записи лікаря на день за часом.</summary>
    /// <param name="doctorCode">Код лікаря.</param>
    /// <param name="date">День.</param>
    /// <returns>Список, можливо порожній.</returns>
    public IReadOnlyList<Appointment> ByDoctorDay(string doctorCode, DateOnly date) =>
        _data.Appointments.OfDoctor(doctorCode)
            .Where(a => DateOnly.FromDateTime(a.Slot.Start.DateTime) == date)
            .OrderBy(a => a.Slot.Start)
            .ToList();

    /// <summary>Завантаження лікаря за день.</summary>
    /// <param name="doctorCode">Код лікаря.</param>
    /// <param name="date">День.</param>
    /// <returns>Звіт або помилка, якщо лікаря немає.</returns>
    public Result<DoctorLoad> LoadOf(string doctorCode, DateOnly date)
    {
        Doctor? doctor = _data.Directory.FindDoctor(doctorCode);
        if (doctor is null)
        {
            return Result<DoctorLoad>.Fail($"Лікаря {doctorCode} немає");
        }

        var active = ByDoctorDay(doctorCode, date)
            .Where(a => a.Status != VisitStatus.Cancelled)
            .ToList();
        var slots = _hours.SlotsOn(date, _clock.LocalTimeZone);
        int free = slots.Count(slot => !active.Any(a => a.Occupies(slot)));
        decimal share = (decimal)(slots.Count - free) / slots.Count;
        int percent = (int)Math.Round(share * FullPercent, MidpointRounding.AwayFromZero);
        var busy = active.Select(a => a.Slot).ToList();
        return Result<DoctorLoad>.Ok(new DoctorLoad(doctor, date, busy, free, percent));
    }
}
