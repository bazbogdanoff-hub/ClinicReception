using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

/// <summary>Умовні дані для тестів: 3 червня 2030, понеділок.</summary>
internal static class Sample
{
    public static readonly DateOnly Day = new(2030, 6, 3);

    public static readonly DateTimeOffset Morning = At(8, 0);

    public static DateTimeOffset At(int hour, int minute) =>
        new(2030, 6, 3, hour, minute, 0, TimeSpan.Zero);

    public static TimeSlot Slot(int hour, int minute, int minutes = 30) =>
        new(At(hour, minute), TimeSpan.FromMinutes(minutes));

    public static Appointment Appointment(int hour = 10, int id = 1) =>
        new(id, 1, "D-01", Slot(hour, 0));

    public static Appointment In(VisitStatus status)
    {
        var appointment = Appointment();
        appointment.Restore([new VisitItem("CONS", 1, 400m)], status, null);
        return appointment;
    }

    public static string Root()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder.GetFiles("ClinicReception.sln").Length == 0)
        {
            folder = folder.Parent
                ?? throw new InvalidOperationException("Не знайдено теку з рішенням.");
        }

        return folder.FullName;
    }
}
