using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Services;

/// <summary>Реєстрація записів і розрахунок їхньої вартості.</summary>
public sealed class AppointmentService
{
    private readonly IAppointmentRepository _repository;

    private readonly IPricingPolicy _pricing;

    /// <summary>Створює сервіс із переданими залежностями.</summary>
    /// <param name="repository">Сховище записів.</param>
    /// <param name="pricing">Правило ціноутворення.</param>
    public AppointmentService(IAppointmentRepository repository, IPricingPolicy pricing)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(pricing);
        _repository = repository;
        _pricing = pricing;
    }

    /// <summary>Зберігає новий запис.</summary>
    /// <param name="appointment">Запис на прийом.</param>
    public void Place(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        _repository.Add(appointment);
    }

    /// <summary>Обчислює вартість запису за чинним правилом.</summary>
    /// <param name="appointment">Запис на прийом.</param>
    /// <returns>Сума цін усіх позицій.</returns>
    public decimal TotalOf(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        return appointment.Items.Sum(_pricing.PriceOf);
    }
}
