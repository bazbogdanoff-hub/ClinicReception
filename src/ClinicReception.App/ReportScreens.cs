using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.App;

/// <summary>Екрани пошуку (UC-05), звіту (UC-06) і довідника.</summary>
public sealed class ReportScreens
{
    private readonly ConsoleIo _io;

    private readonly QueryService _queries;

    private readonly IClinicDirectory _directory;

    /// <summary>Створює екрани.</summary>
    /// <param name="io">Ввід-вивід.</param>
    /// <param name="queries">Пошук і звіт.</param>
    /// <param name="directory">Довідники.</param>
    public ReportScreens(ConsoleIo io, QueryService queries, IClinicDirectory directory)
    {
        ArgumentNullException.ThrowIfNull(io);
        ArgumentNullException.ThrowIfNull(queries);
        ArgumentNullException.ThrowIfNull(directory);
        _io = io;
        _queries = queries;
        _directory = directory;
    }

    /// <summary>Записи пацієнта.</summary>
    public void ByPatient() => Show(_queries.ByPatient(_io.AskNumber("Номер пацієнта")));

    /// <summary>Записи лікаря на день.</summary>
    public void ByDoctorDay()
    {
        string doctor = _io.AskText("Код лікаря").ToUpperInvariant();
        Show(_queries.ByDoctorDay(doctor, _io.AskDate("Дата")));
    }

    /// <summary>Звіт про завантаження.</summary>
    public void Load()
    {
        string doctor = _io.AskText("Код лікаря").ToUpperInvariant();
        var result = _queries.LoadOf(doctor, _io.AskDate("Дата"));
        if (!result.IsSuccess)
        {
            _io.Say($"Помилка: {result.Error}");
            return;
        }

        DoctorLoad load = result.Value!;
        _io.Say($"Лікар {load.Doctor.FullName}, {load.Date:dd.MM.yyyy}");
        foreach (TimeSlot slot in load.Busy)
        {
            _io.Say($"  зайнято {ViewText.Time(slot)}");
        }

        _io.Say($"Вільних слотів: {load.FreeCount}, завантаження {load.Percent} %");
    }

    /// <summary>Список лікарів.</summary>
    public void Doctors()
    {
        foreach (Doctor doctor in _directory.Doctors)
        {
            _io.Say($"  {doctor.Code} {doctor.FullName}, {doctor.Specialty}, "
                + $"{doctor.ConsultationFee:0.00} грн");
        }
    }

    private void Show(IReadOnlyList<Appointment> found)
    {
        if (found.Count == 0)
        {
            _io.Say("Записів немає.");
        }

        foreach (Appointment appointment in found)
        {
            _io.Say($"  {ViewText.Line(appointment)}");
        }
    }
}
