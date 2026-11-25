namespace ClinicReception.Core.Domain;

/// <summary>Запис пацієнта на прийом до лікаря: агрегат із позиціями та станом.</summary>
public sealed class Appointment
{
    private readonly List<VisitItem> _items = new();

    /// <summary>Створює призначений запис без позицій.</summary>
    /// <param name="id">Номер запису, додатний.</param>
    /// <param name="patientId">Номер пацієнта, додатний.</param>
    /// <param name="doctorCode">Код лікаря, не порожній.</param>
    /// <param name="scheduledAt">Дата й час прийому.</param>
    public Appointment(int id, int patientId, string doctorCode, DateTimeOffset scheduledAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(patientId);
        ArgumentException.ThrowIfNullOrWhiteSpace(doctorCode);
        Id = id;
        PatientId = patientId;
        DoctorCode = doctorCode;
        ScheduledAt = scheduledAt;
    }

    /// <summary>Номер запису.</summary>
    public int Id { get; }

    /// <summary>Номер пацієнта.</summary>
    public int PatientId { get; }

    /// <summary>Код лікаря.</summary>
    public string DoctorCode { get; }

    /// <summary>Дата й час прийому.</summary>
    public DateTimeOffset ScheduledAt { get; }

    /// <summary>Поточний стан запису. Змінюється лише методами переходів.</summary>
    public VisitStatus Status { get; private set; } = VisitStatus.Scheduled;

    /// <summary>Позиції прийому, доступні тільки для читання.</summary>
    public IReadOnlyList<VisitItem> Items => _items.AsReadOnly();

    /// <summary>Додає позицію до призначеного запису.</summary>
    /// <param name="item">Позиція прийому.</param>
    public void AddItem(VisitItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureStatus(VisitStatus.Scheduled);
        _items.Add(item);
    }

    /// <summary>Підтверджує призначений запис, у якому є позиції.</summary>
    public void Confirm()
    {
        EnsureStatus(VisitStatus.Scheduled);
        if (_items.Count == 0)
        {
            throw new InvalidOperationException("Запис без позицій не можна підтвердити.");
        }

        Status = VisitStatus.Confirmed;
    }

    /// <summary>Позначає підтверджений прийом проведеним.</summary>
    public void Complete()
    {
        EnsureStatus(VisitStatus.Confirmed);
        Status = VisitStatus.Completed;
    }

    /// <summary>Скасовує призначений запис або підтверджений до часу прийому.</summary>
    /// <param name="now">Поточний час.</param>
    public void Cancel(DateTimeOffset now)
    {
        bool isConfirmedInTime = Status == VisitStatus.Confirmed && now < ScheduledAt;
        if (Status != VisitStatus.Scheduled && !isConfirmedInTime)
        {
            throw new InvalidOperationException($"Скасування зі стану {Status} заборонене.");
        }

        Status = VisitStatus.Cancelled;
    }

    /// <summary>Позначає, що пацієнт не з'явився на підтверджений прийом.</summary>
    /// <param name="now">Поточний час.</param>
    public void MarkNoShow(DateTimeOffset now)
    {
        EnsureStatus(VisitStatus.Confirmed);
        if (now < ScheduledAt)
        {
            throw new InvalidOperationException("Час прийому ще не настав.");
        }

        Status = VisitStatus.NoShow;
    }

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

    private void EnsureStatus(VisitStatus expected)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException(
                $"Дія дозволена лише у стані {expected}, поточний стан {Status}.");
        }
    }
}
