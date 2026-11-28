namespace ClinicReception.Core.Domain;

/// <summary>Запис на прийом: документ зі станом.</summary>
public sealed class Appointment
{
    private readonly List<VisitItem> _items = new();

    /// <summary>Створює запис у стані «призначено».</summary>
    /// <param name="id">Номер запису.</param>
    /// <param name="patientId">Номер пацієнта.</param>
    /// <param name="doctorCode">Код лікаря.</param>
    /// <param name="slot">Час прийому.</param>
    public Appointment(int id, int patientId, string doctorCode, TimeSlot slot)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(patientId);
        ArgumentException.ThrowIfNullOrWhiteSpace(doctorCode);
        ArgumentNullException.ThrowIfNull(slot);
        Id = id;
        PatientId = patientId;
        DoctorCode = doctorCode;
        Slot = slot;
    }

    /// <summary>Номер запису.</summary>
    public int Id { get; }

    /// <summary>Номер пацієнта.</summary>
    public int PatientId { get; }

    /// <summary>Код лікаря.</summary>
    public string DoctorCode { get; }

    /// <summary>Час прийому.</summary>
    public TimeSlot Slot { get; private set; }

    /// <summary>Поточний стан.</summary>
    public VisitStatus Status { get; private set; } = VisitStatus.Scheduled;

    /// <summary>Причина скасування, якщо запис скасовано.</summary>
    public string? CancelReason { get; private set; }

    /// <summary>Позиції прийому.</summary>
    public IReadOnlyList<VisitItem> Items => _items.AsReadOnly();

    /// <summary>Чи займає запис вказаний час лікаря.</summary>
    /// <param name="slot">Час.</param>
    /// <returns>true для нескасованого запису з перетином.</returns>
    public bool Occupies(TimeSlot slot) =>
        Status != VisitStatus.Cancelled && Slot.Overlaps(slot);

    /// <summary>Відновлює збережений запис.</summary>
    /// <param name="items">Позиції.</param>
    /// <param name="status">Стан.</param>
    /// <param name="cancelReason">Причина скасування.</param>
    public void Restore(IEnumerable<VisitItem> items, VisitStatus status, string? cancelReason)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (_items.Count > 0 || Status != VisitStatus.Scheduled)
        {
            throw new InvalidOperationException("Відновити можна тільки новий запис.");
        }

        _items.AddRange(items);
        Status = status;
        CancelReason = cancelReason;
    }

    /// <summary>Додає позицію.</summary>
    /// <param name="item">Позиція.</param>
    public void AddItem(VisitItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Require(Status == VisitStatus.Scheduled, "appointment.editable", "додати позицію");
        _items.Add(item);
    }

    /// <summary>Підтверджує запис.</summary>
    public void Confirm()
    {
        Require(Status == VisitStatus.Scheduled, "appointment.confirmable", "підтвердити");
        Require(_items.Count > 0, "appointment.empty", "підтвердити без позицій");
        Status = VisitStatus.Confirmed;
    }

    /// <summary>Позначає прийом проведеним.</summary>
    public void Complete()
    {
        Require(Status == VisitStatus.Confirmed, "appointment.completable", "провести");
        Status = VisitStatus.Completed;
    }

    /// <summary>Скасовує запис. Підтверджений - лише до початку прийому.</summary>
    /// <param name="reason">Причина.</param>
    /// <param name="now">Поточний час.</param>
    public void Cancel(string reason, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        bool allowed = Status == VisitStatus.Scheduled
            || (Status == VisitStatus.Confirmed && now < Slot.Start);
        Require(allowed, "appointment.cancellable", "скасувати");
        Status = VisitStatus.Cancelled;
        CancelReason = reason;
    }

    /// <summary>Позначає неявку, коли час прийому настав.</summary>
    /// <param name="now">Поточний час.</param>
    public void MarkNoShow(DateTimeOffset now)
    {
        Require(Status == VisitStatus.Confirmed, "appointment.noshow", "позначити неявку");
        Require(now >= Slot.Start, "appointment.early", "позначити неявку до прийому");
        Status = VisitStatus.NoShow;
    }

    /// <summary>Переносить на інший час; запис треба підтвердити знову.</summary>
    /// <param name="slot">Новий час.</param>
    /// <param name="now">Поточний час.</param>
    public void Reschedule(TimeSlot slot, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(slot);
        bool open = Status is VisitStatus.Scheduled or VisitStatus.Confirmed;
        Require(open && now < Slot.Start, "appointment.movable", "перенести");
        Slot = slot;
        Status = VisitStatus.Scheduled;
    }

    private void Require(bool allowed, string rule, string action)
    {
        if (!allowed)
        {
            throw new DomainRuleException(rule, $"Запис {Id} (стан {Status}): не можна {action}.");
        }
    }
}
