using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.App;

/// <summary>Екрани запису (UC-01) і перенесення (UC-02).</summary>
public sealed class BookingScreens
{
    private readonly ConsoleIo _io;

    private readonly BookingService _booking;

    private readonly AppointmentPrinter _printer;

    /// <summary>Створює екрани.</summary>
    /// <param name="io">Ввід-вивід.</param>
    /// <param name="booking">Сервіс запису.</param>
    /// <param name="printer">Друк результату.</param>
    public BookingScreens(ConsoleIo io, BookingService booking, AppointmentPrinter printer)
    {
        ArgumentNullException.ThrowIfNull(io);
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(printer);
        _io = io;
        _booking = booking;
        _printer = printer;
    }

    /// <summary>Записати пацієнта.</summary>
    public void Book()
    {
        int patient = _io.AskNumber("Номер пацієнта");
        string doctor = _io.AskText("Код лікаря").ToUpperInvariant();
        TimeSlot? slot = PickSlot(doctor);
        if (slot is not null)
        {
            _printer.Show(_booking.Book(new BookingRequest(patient, doctor, slot.Start)));
        }
    }

    /// <summary>Перенести запис.</summary>
    public void Reschedule()
    {
        int id = _io.AskNumber("Номер запису");
        Appointment? appointment = _booking.Find(id);
        if (appointment is null)
        {
            _io.Say($"Помилка: Запису {id} немає");
            return;
        }

        TimeSlot? slot = PickSlot(appointment.DoctorCode);
        if (slot is not null)
        {
            _printer.Show(_booking.Reschedule(id, slot.Start));
        }
    }

    private TimeSlot? PickSlot(string doctor)
    {
        var free = _booking.FreeSlots(doctor, _io.AskDate("Дата"));
        if (!free.IsSuccess)
        {
            _io.Say($"Помилка: {free.Error}");
            return null;
        }

        if (free.Value!.Count == 0)
        {
            _io.Say("Вільних слотів немає, оберіть іншу дату.");
            return null;
        }

        return _io.Choose(free.Value, ViewText.Time);
    }
}
