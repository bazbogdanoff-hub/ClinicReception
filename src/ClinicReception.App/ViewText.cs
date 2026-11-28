using ClinicReception.Core.Domain;

namespace ClinicReception.App;

/// <summary>Як записи виглядають на екрані.</summary>
public static class ViewText
{
    private static readonly Dictionary<VisitStatus, string> _names = new()
    {
        [VisitStatus.Scheduled] = "призначено",
        [VisitStatus.Confirmed] = "підтверджено",
        [VisitStatus.Completed] = "проведено",
        [VisitStatus.Cancelled] = "скасовано",
        [VisitStatus.NoShow] = "неявка",
    };

    /// <summary>Рядок про запис.</summary>
    /// <param name="appointment">Запис.</param>
    /// <returns>Текст.</returns>
    public static string Line(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        return $"№{appointment.Id} {appointment.Slot.Start:dd.MM.yyyy HH:mm}, "
            + $"лікар {appointment.DoctorCode}, пацієнт {appointment.PatientId}, "
            + _names[appointment.Status];
    }

    /// <summary>Час слоту.</summary>
    /// <param name="slot">Слот.</param>
    /// <returns>Текст виду 09:00-09:30.</returns>
    public static string Time(TimeSlot slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        return $"{slot.Start:HH:mm}-{slot.End:HH:mm}";
    }
}
