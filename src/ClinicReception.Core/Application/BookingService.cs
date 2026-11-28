using ClinicReception.Core.Domain;
using Microsoft.Extensions.Logging;

namespace ClinicReception.Core.Application;

/// <summary>Запис на прийом (UC-01) і перенесення (UC-02).</summary>
public sealed class BookingService
{
    private const string ConsultationCode = "CONS";

    private readonly ClinicData _data;

    private readonly FreeSlotFinder _finder;

    private readonly TimeProvider _clock;

    private readonly ILogger<BookingService> _logger;

    /// <summary>Створює сервіс.</summary>
    /// <param name="data">Дані клініки.</param>
    /// <param name="finder">Добір слоту.</param>
    /// <param name="clock">Годинник.</param>
    /// <param name="logger">Журнал.</param>
    public BookingService(
        ClinicData data,
        FreeSlotFinder finder,
        TimeProvider clock,
        ILogger<BookingService> logger)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(finder);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(logger);
        _data = data;
        _finder = finder;
        _clock = clock;
        _logger = logger;
    }

    /// <summary>Шукає запис.</summary>
    /// <param name="appointmentId">Номер.</param>
    /// <returns>Запис або null.</returns>
    public Appointment? Find(int appointmentId) => _data.Appointments.GetById(appointmentId);

    /// <summary>Вільні слоти лікаря на день.</summary>
    /// <param name="doctorCode">Код лікаря.</param>
    /// <param name="date">День.</param>
    /// <returns>Слоти або помилка, якщо лікаря немає.</returns>
    public Result<IReadOnlyList<TimeSlot>> FreeSlots(string doctorCode, DateOnly date)
    {
        if (_data.Directory.FindDoctor(doctorCode) is null)
        {
            return Result<IReadOnlyList<TimeSlot>>.Fail($"Лікаря {doctorCode} немає");
        }

        return Result<IReadOnlyList<TimeSlot>>.Ok(_finder.FreeSlots(
            date,
            _clock.LocalTimeZone,
            _data.Appointments.OfDoctor(doctorCode),
            _clock.GetLocalNow()));
    }

    /// <summary>Створює запис із позицією консультації.</summary>
    /// <param name="request">Запит.</param>
    /// <returns>Запис або помилка вводу.</returns>
    /// <exception cref="DomainRuleException">Слот зайнятий або недоступний.</exception>
    public Result<Appointment> Book(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        _logger.LogInformation("UC-01 початок, лікар {Doctor}", request.DoctorCode);
        Doctor? doctor = _data.Directory.FindDoctor(request.DoctorCode);
        if (doctor is null || _data.Directory.FindPatient(request.PatientId) is null)
        {
            return Reject("UC-01", "Пацієнта чи лікаря не знайдено");
        }

        // TODO TD-01: не перевіряється, чи пацієнт уже записаний на цей час.
        TimeSlot slot = RequireFree(request.Start, _data.Appointments.OfDoctor(doctor.Code));
        var appointment = new Appointment(NextId(), request.PatientId, doctor.Code, slot);
        appointment.AddItem(new VisitItem(ConsultationCode, 1, doctor.ConsultationFee));
        _data.Appointments.Add(appointment);
        _data.Appointments.Save();
        _logger.LogInformation("UC-01 завершено, запис {Id}", appointment.Id);
        return Result<Appointment>.Ok(appointment);
    }

    /// <summary>Переносить запис на новий час того самого лікаря.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <param name="start">Новий початок.</param>
    /// <returns>Запис або помилка, якщо запису немає.</returns>
    /// <exception cref="DomainRuleException">Час зайнятий або стан не дозволяє.</exception>
    public Result<Appointment> Reschedule(int appointmentId, DateTimeOffset start)
    {
        _logger.LogInformation("UC-02 початок, запис {Id}", appointmentId);
        Appointment? appointment = Find(appointmentId);
        if (appointment is null)
        {
            return Reject("UC-02", $"Запису {appointmentId} немає");
        }

        var others = _data.Appointments.OfDoctor(appointment.DoctorCode)
            .Where(a => a.Id != appointmentId);
        appointment.Reschedule(RequireFree(start, others), _clock.GetLocalNow());
        _data.Appointments.Save();
        _logger.LogInformation("UC-02 завершено, запис {Id}", appointmentId);
        return Result<Appointment>.Ok(appointment);
    }

    private Result<Appointment> Reject(string scenario, string error)
    {
        _logger.LogWarning("{Scenario} відхилено: {Error}", scenario, error);
        return Result<Appointment>.Fail(error);
    }

    private TimeSlot RequireFree(DateTimeOffset start, IEnumerable<Appointment> busy)
    {
        var slot = new TimeSlot(start, _finder.Hours.SlotLength);
        if (!_finder.IsFree(slot, busy, _clock.GetLocalNow()))
        {
            throw new DomainRuleException(
                "slot.busy",
                $"Час {start:dd.MM HH:mm} зайнятий, минув або поза робочими годинами.");
        }

        return slot;
    }

    private int NextId() =>
        _data.Appointments.GetAll().Select(a => a.Id).DefaultIfEmpty().Max() + 1;
}
