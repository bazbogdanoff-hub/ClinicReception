using ClinicReception.Core.Domain;
using Microsoft.Extensions.Logging;

namespace ClinicReception.Core.Application;

/// <summary>Зміни стану запису: скасування (UC-03), прийом (UC-04).</summary>
public sealed class VisitService
{
    private readonly IAppointmentRepository _repository;

    private readonly TimeProvider _clock;

    private readonly ILogger<VisitService> _logger;

    /// <summary>Створює сервіс.</summary>
    /// <param name="repository">Сховище.</param>
    /// <param name="clock">Годинник.</param>
    /// <param name="logger">Журнал.</param>
    public VisitService(
        IAppointmentRepository repository,
        TimeProvider clock,
        ILogger<VisitService> logger)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(logger);
        _repository = repository;
        _clock = clock;
        _logger = logger;
    }

    /// <summary>Додає позицію.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <param name="item">Позиція.</param>
    /// <returns>Запис або помилка.</returns>
    public Result<Appointment> AddItem(int appointmentId, VisitItem item) =>
        Change(appointmentId, "UC-04 позиція", a => a.AddItem(item));

    /// <summary>Підтверджує запис.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <returns>Запис або помилка.</returns>
    public Result<Appointment> Confirm(int appointmentId) =>
        Change(appointmentId, "UC-04 підтвердження", a => a.Confirm());

    /// <summary>Позначає прийом проведеним.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <returns>Запис або помилка.</returns>
    public Result<Appointment> Complete(int appointmentId) =>
        Change(appointmentId, "UC-04 проведення", a => a.Complete());

    /// <summary>Позначає неявку.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <returns>Запис або помилка.</returns>
    public Result<Appointment> MarkNoShow(int appointmentId) =>
        Change(appointmentId, "UC-04 неявка", a => a.MarkNoShow(_clock.GetLocalNow()));

    /// <summary>Скасовує запис. Причина в журнал не пишеться.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <param name="reason">Причина, не порожня.</param>
    /// <returns>Запис або помилка.</returns>
    public Result<Appointment> Cancel(int appointmentId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return Reject("UC-03", "Вкажіть причину скасування");
        }

        return Change(appointmentId, "UC-03", a => a.Cancel(reason, _clock.GetLocalNow()));
    }

    private Result<Appointment> Change(int id, string scenario, Action<Appointment> action)
    {
        _logger.LogInformation("{Scenario} початок, запис {Id}", scenario, id);
        Appointment? appointment = _repository.GetById(id);
        if (appointment is null)
        {
            return Reject(scenario, $"Запису {id} немає");
        }

        // TODO TD-03: якщо Save впаде, у пам'яті лишиться новий стан.
        action(appointment);
        _repository.Save();
        _logger.LogInformation("{Scenario} завершено, стан {Status}", scenario, appointment.Status);
        return Result<Appointment>.Ok(appointment);
    }

    private Result<Appointment> Reject(string scenario, string error)
    {
        _logger.LogWarning("{Scenario} відхилено: {Error}", scenario, error);
        return Result<Appointment>.Fail(error);
    }
}
