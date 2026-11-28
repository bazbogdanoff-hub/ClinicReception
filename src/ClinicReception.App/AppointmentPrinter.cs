using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.App;

/// <summary>Показує результат дії із записом.</summary>
public sealed class AppointmentPrinter
{
    private readonly ConsoleIo _io;

    private readonly VisitPricing _pricing;

    /// <summary>Створює друк.</summary>
    /// <param name="io">Ввід-вивід.</param>
    /// <param name="pricing">Розрахунок вартості.</param>
    public AppointmentPrinter(ConsoleIo io, VisitPricing pricing)
    {
        ArgumentNullException.ThrowIfNull(io);
        ArgumentNullException.ThrowIfNull(pricing);
        _io = io;
        _pricing = pricing;
    }

    /// <summary>Друкує запис із сумою або помилку.</summary>
    /// <param name="result">Результат сценарію.</param>
    public void Show(Result<Appointment> result)
    {
        if (!result.IsSuccess)
        {
            _io.Say($"Помилка: {result.Error}");
            return;
        }

        Appointment appointment = result.Value!;
        decimal total = _pricing.TotalOf(appointment);
        _io.Say($"{ViewText.Line(appointment)}, сума {total:0.00} грн");
    }
}
