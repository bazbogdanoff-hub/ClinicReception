using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Errors;
using Microsoft.Extensions.Logging;

namespace ClinicReception.Core.Services;

/// <summary>Реєстрація записів і розрахунок їхньої вартості.</summary>
public sealed class AppointmentService
{
    private const decimal BulkThreshold = 1000m;

    private const decimal BulkDiscount = 50m;

    private readonly IAppointmentRepository _repository;

    private readonly IPricingPolicy _pricing;

    private readonly INotifier _notifier;

    private readonly ILogger<AppointmentService> _logger;

    private readonly TimeProvider _clock;

    /// <summary>Створює сервіс із переданими залежностями.</summary>
    /// <param name="repository">Сховище записів.</param>
    /// <param name="pricing">Правило ціноутворення.</param>
    /// <param name="notifier">Сповіщення про новий запис.</param>
    /// <param name="logger">Журнал подій сервісу.</param>
    /// <param name="clock">Годинник; без нього береться системний.</param>
    public AppointmentService(
        IAppointmentRepository repository,
        IPricingPolicy pricing,
        INotifier notifier,
        ILogger<AppointmentService> logger,
        TimeProvider? clock = null)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(pricing);
        ArgumentNullException.ThrowIfNull(notifier);
        ArgumentNullException.ThrowIfNull(logger);
        _repository = repository;
        _pricing = pricing;
        _notifier = notifier;
        _logger = logger;
        _clock = clock ?? TimeProvider.System;
    }

    /// <summary>Зберігає новий запис і сповіщає про нього.</summary>
    /// <param name="appointment">Запис на прийом.</param>
    public void Place(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        using var scope = BeginAppointmentScope(appointment.Id);
        _repository.Add(appointment);
        _logger.LogInformation(
            "Запис збережено, лікар {DoctorCode}, позицій {ItemCount}",
            appointment.DoctorCode,
            appointment.Items.Count);
        _notifier.Notify($"Запис {appointment.Id}: {TotalOf(appointment):0.00}");
    }

    /// <summary>Додає готову позицію до призначеного запису.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <param name="item">Перевірена позиція.</param>
    /// <exception cref="DomainRuleException">Запису немає або його вже не редагують.</exception>
    public void AddItem(int appointmentId, VisitItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        using var scope = BeginAppointmentScope(appointmentId);
        Appointment appointment = Find(appointmentId);
        if (appointment.Status != VisitStatus.Scheduled)
        {
            throw new DomainRuleException(
                "appointment.editable",
                $"Запис {appointmentId} у стані {appointment.Status}, позиції не додаються");
        }

        appointment.AddItem(item);
        _logger.LogInformation(
            "Додано позицію {ServiceCode}, кількість {Quantity}",
            item.ServiceCode,
            item.Quantity);
    }

    /// <summary>Підтверджує призначений запис із позиціями.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <exception cref="DomainRuleException">
    /// Запису немає або його не можна підтвердити.
    /// </exception>
    public void Confirm(int appointmentId)
    {
        using var scope = BeginAppointmentScope(appointmentId);
        Appointment appointment = Find(appointmentId);
        if (appointment.Status != VisitStatus.Scheduled)
        {
            throw new DomainRuleException(
                "appointment.confirmable",
                $"Запис {appointmentId} у стані {appointment.Status}, підтвердити не можна");
        }

        if (appointment.Items.Count == 0)
        {
            throw new DomainRuleException(
                "appointment.empty",
                $"У записі {appointmentId} немає позицій");
        }

        appointment.Confirm();
        _logger.LogInformation("Запис підтверджено");
    }

    /// <summary>
    /// Читає запис зі сховища. Збої сховища не перехоплює: тут їм нема чим допомогти.
    /// </summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <returns>Запис або null, якщо такого номера немає.</returns>
    public Appointment? Load(int appointmentId) => _repository.GetById(appointmentId);

    /// <summary>Скасовує запис.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <param name="reason">Причина скасування.</param>
    /// <exception cref="DomainRuleException">Запису немає або його не можна скасувати.</exception>
    public void Cancel(int appointmentId, string reason)
    {
        using var scope = BeginAppointmentScope(appointmentId);
        Appointment appointment = Find(appointmentId);
        _logger.LogDebug("Скасування зі стану {Status}", appointment.Status);
        try
        {
            appointment.Cancel(_clock.GetUtcNow());
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Скасування відхилено: стан {Status}", appointment.Status);
            throw new DomainRuleException("appointment.cancellable", ex.Message, ex);
        }

        _logger.LogInformation("Запис скасовано, причина: {Reason}", reason);
        try
        {
            _notifier.Notify($"Запис {appointmentId} скасовано: {reason}");
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "Збій сповіщення, запис {AppointmentId}", appointmentId);
            throw;
        }
    }

    /// <summary>Обчислює вартість запису: ціни позицій і знижка за велику суму.</summary>
    /// <param name="appointment">Запис на прийом.</param>
    /// <returns>Сума до сплати.</returns>
    public decimal TotalOf(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        decimal total = appointment.Items.Sum(_pricing.PriceOf);
        _logger.LogDebug("Сума позицій {Total}, запис {AppointmentId}", total, appointment.Id);
        return total > BulkThreshold ? total - BulkDiscount : total;
    }

    private IDisposable? BeginAppointmentScope(int appointmentId) =>
        _logger.BeginScope("Appointment:{AppointmentId}", appointmentId);

    private Appointment Find(int appointmentId) =>
        _repository.GetById(appointmentId)
        ?? throw new DomainRuleException(
            "appointment.exists",
            $"Запис {appointmentId} не знайдено");
}
