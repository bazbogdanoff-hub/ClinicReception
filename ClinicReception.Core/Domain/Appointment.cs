namespace ClinicReception.Core.Domain;

/// <summary>Запис пацієнта на прийом до лікаря.</summary>
public sealed class Appointment
{
    private readonly List<VisitItem> _items = new();

    public int Id { get; init; }

    public int PatientId { get; init; }

    public string DoctorCode { get; init; } = string.Empty;

    public VisitStatus Status { get; set; } = VisitStatus.Scheduled;

    public DateTimeOffset ScheduledAt { get; init; }

    public IReadOnlyList<VisitItem> Items => _items;

    /// <summary>Додає позицію до прийому.</summary>
    public void AddItem(VisitItem item) => _items.Add(item);

    /// <summary>Обчислює вартість прийому.</summary>
    public decimal Total()
    {
        decimal sum = 0m;

        foreach (VisitItem item in _items)
        {
            sum += item.Amount;
        }

        return sum;
    }
}
