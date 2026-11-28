using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Infrastructure;

/// <summary>Вигляд запису у файлі, щоб домен не знав про JSON.</summary>
internal sealed record AppointmentRecord
{
    /// <summary>Номер.</summary>
    public int Id { get; init; }

    /// <summary>Пацієнт.</summary>
    public int PatientId { get; init; }

    /// <summary>Лікар.</summary>
    public string DoctorCode { get; init; } = string.Empty;

    /// <summary>Час.</summary>
    public TimeSlot? Slot { get; init; }

    /// <summary>Стан.</summary>
    public VisitStatus Status { get; init; }

    /// <summary>Причина.</summary>
    public string? CancelReason { get; init; }

    /// <summary>Позиції.</summary>
    public List<VisitItem> Items { get; init; } = [];

    /// <summary>Із запису у вигляд файлу.</summary>
    public static AppointmentRecord From(Appointment source) => new()
    {
        Id = source.Id,
        PatientId = source.PatientId,
        DoctorCode = source.DoctorCode,
        Slot = source.Slot,
        Status = source.Status,
        CancelReason = source.CancelReason,
        Items = source.Items.ToList(),
    };

    /// <summary>Із вигляду файлу в запис.</summary>
    public Appointment ToAppointment()
    {
        var appointment = new Appointment(Id, PatientId, DoctorCode, Slot!);
        appointment.Restore(Items, Status, CancelReason);
        return appointment;
    }
}
