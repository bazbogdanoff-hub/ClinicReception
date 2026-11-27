using System.Globalization;
using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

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

    /// <summary>Додає позицію з рядків вводу (без барикади).</summary>
    /// <param name="appointmentId">Номер запису.</param>
    /// <param name="serviceCode">Код послуги.</param>
    /// <param name="quantity">Кількість рядком.</param>
    /// <param name="price">Ціна рядком.</param>
    public void AddItem(int appointmentId, string serviceCode, string quantity, string price)
    {
        Appointment appointment = _repository.GetById(appointmentId);
        int parsedQuantity = int.Parse(quantity, CultureInfo.CurrentCulture);
        decimal parsedPrice = decimal.Parse(price, CultureInfo.CurrentCulture);
        appointment.AddItem(new VisitItem(serviceCode, parsedQuantity, parsedPrice));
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
