using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.App;

/// <summary>Екрани скасування (UC-03) і прийому (UC-04).</summary>
public sealed class VisitScreens
{
    private readonly ConsoleIo _io;

    private readonly VisitService _visits;

    private readonly AppointmentPrinter _printer;

    /// <summary>Створює екрани.</summary>
    /// <param name="io">Ввід-вивід.</param>
    /// <param name="visits">Сервіс прийому.</param>
    /// <param name="printer">Друк результату.</param>
    public VisitScreens(ConsoleIo io, VisitService visits, AppointmentPrinter printer)
    {
        ArgumentNullException.ThrowIfNull(io);
        ArgumentNullException.ThrowIfNull(visits);
        ArgumentNullException.ThrowIfNull(printer);
        _io = io;
        _visits = visits;
        _printer = printer;
    }

    /// <summary>Скасувати запис.</summary>
    public void Cancel()
    {
        int id = AskId();
        _printer.Show(_visits.Cancel(id, _io.AskText("Причина")));
    }

    /// <summary>Підтвердити запис.</summary>
    public void Confirm() => _printer.Show(_visits.Confirm(AskId()));

    /// <summary>Позначити проведеним.</summary>
    public void Complete() => _printer.Show(_visits.Complete(AskId()));

    /// <summary>Позначити неявку.</summary>
    public void NoShow() => _printer.Show(_visits.MarkNoShow(AskId()));

    /// <summary>Додати позицію.</summary>
    public void AddItem()
    {
        int id = AskId();
        _printer.Show(_visits.AddItem(id, AskItem()));
    }

    private int AskId() => _io.AskNumber("Номер запису");

    private VisitItem AskItem()
    {
        while (true)
        {
            var parsed = VisitItemParser.Parse(
                _io.Ask("Код послуги"),
                _io.Ask("Кількість"),
                _io.Ask("Ціна"));
            if (parsed.IsSuccess)
            {
                return parsed.Value!;
            }

            _io.Say($"Помилка: {parsed.Error}");
        }
    }
}
