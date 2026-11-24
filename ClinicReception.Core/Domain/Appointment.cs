namespace ClinicReception.Core.Domain;

/// <summary>Запис пацієнта на прийом до лікаря.</summary>
public sealed class Appointment
{
    private readonly List<VisitItem> _items = new();

    /// <summary>Номер запису.</summary>
    public int Id { get; init; }

    /// <summary>Номер пацієнта.</summary>
    public int PatientId { get; init; }

    /// <summary>Код лікаря.</summary>
    public string DoctorCode { get; init; } = string.Empty;

    /// <summary>Поточний стан запису.</summary>
    public VisitStatus Status { get; set; } = VisitStatus.Scheduled;

    /// <summary>Дата й час прийому.</summary>
    public DateTimeOffset ScheduledAt { get; init; }

    /// <summary>Позиції прийому.</summary>
    public IReadOnlyList<VisitItem> Items => _items;

    /// <summary>Додає позицію до прийому.</summary>
    /// <param name="item">Позиція прийому.</param>
    public void AddItem(VisitItem item) => _items.Add(item);

    /// <summary>Обчислює вартість прийому.</summary>
    /// <returns>Сума всіх позицій.</returns>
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
