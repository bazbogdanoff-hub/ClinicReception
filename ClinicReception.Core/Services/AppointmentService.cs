using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Errors;

namespace ClinicReception.Core.Services;

/// <summary>Реєстрація записів і розрахунок їхньої вартості.</summary>
public sealed class AppointmentService
{
    private const decimal BulkThreshold = 1000m;

    private const decimal BulkDiscount = 50m;

    private readonly IAppointmentRepository _repository;

    private readonly IPricingPolicy _pricing;

    private readonly INotifier _notifier;

    /// <summary>Створює сервіс із переданими залежностями.</summary>
    /// <param name="repository">Сховище записів.</param>
    /// <param name="pricing">Правило ціноутворення.</param>
    /// <param name="notifier">Сповіщення про новий запис.</param>
    public AppointmentService(
        IAppointmentRepository repository,
        IPricingPolicy pricing,
        INotifier notifier)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(pricing);
        ArgumentNullException.ThrowIfNull(notifier);
        _repository = repository;
        _pricing = pricing;
        _notifier = notifier;
    }

    /// <summary>Зберігає новий запис і сповіщає про нього.</summary>
    /// <param name="appointment">Запис на прийом.</param>
    public void Place(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        _repository.Add(appointment);
        _notifier.Notify($"Запис {appointment.Id}: {TotalOf(appointment):0.00}");
    }

    /// <summary>Додає готову позицію до призначеного запису.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <param name="item">Перевірена позиція.</param>
    /// <exception cref="DomainRuleException">Запису немає або його вже не редагують.</exception>
    public void AddItem(int appointmentId, VisitItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Appointment appointment = _repository.GetById(appointmentId)
            ?? throw new DomainRuleException(
                "appointment.exists",
                $"Запис {appointmentId} не знайдено");
        if (appointment.Status != VisitStatus.Scheduled)
        {
            throw new DomainRuleException(
                "appointment.editable",
                $"Запис {appointmentId} у стані {appointment.Status}, позиції не додаються");
        }

        appointment.AddItem(item);
    }

    /// <summary>Підтверджує запис і повідомляє про невдачу кодом.</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <returns>0, або -1, -2, -3 при помилці.</returns>
    public int Confirm(int appointmentId)
    {
        Appointment? appointment = _repository.GetById(appointmentId);
        if (appointment == null)
        {
            return -1;
        }

        if (appointment.Status != VisitStatus.Scheduled)
        {
            return -2;
        }

        if (appointment.Items.Count == 0)
        {
            return -3;
        }

        appointment.Confirm();
        return 0;
    }

    /// <summary>Обчислює вартість запису: ціни позицій і знижка за велику суму.</summary>
    /// <param name="appointment">Запис на прийом.</param>
    /// <returns>Сума до сплати.</returns>
    public decimal TotalOf(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        decimal total = appointment.Items.Sum(_pricing.PriceOf);
        return total > BulkThreshold ? total - BulkDiscount : total;
    }
}
