namespace ClinicReception.Core.Domain;

/// <summary>Архівний запис: містить завершений запис і не дає його змінювати.</summary>
public sealed class ArchivedAppointment
{
    private readonly Appointment _source;

    /// <summary>Архівує запис у кінцевому стані.</summary>
    /// <param name="source">Проведений, скасований або пропущений запис.</param>
    /// <param name="archivedAt">Дата архівування.</param>
    public ArchivedAppointment(Appointment source, DateOnly archivedAt)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Status is VisitStatus.Scheduled or VisitStatus.Confirmed)
        {
            throw new InvalidOperationException("Архівувати можна лише завершений запис.");
        }

        _source = source;
        ArchivedAt = archivedAt;
    }

    /// <summary>Номер запису.</summary>
    public int Id => _source.Id;

    /// <summary>Кінцевий стан запису.</summary>
    public VisitStatus Status => _source.Status;

    /// <summary>Позиції запису, тільки для читання.</summary>
    public IReadOnlyList<VisitItem> Lines => _source.Items;

    /// <summary>Дата архівування.</summary>
    public DateOnly ArchivedAt { get; }
}
