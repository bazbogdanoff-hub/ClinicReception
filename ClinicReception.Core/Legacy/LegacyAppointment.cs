namespace ClinicReception.Core.Legacy;

/// <summary>Старий запис на прийом.</summary>
public class LegacyAppointment
{
    /// <summary>Номер запису.</summary>
    public int Id { get; set; }

    /// <summary>Стан запису числом.</summary>
    public int Status { get; set; }

    /// <summary>Сума запису.</summary>
    public decimal Total { get; set; }

    /// <summary>Пошта пацієнта.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Позиції запису.</summary>
    public List<LegacyLine> Lines { get; set; } = new();

    /// <summary>Додає позицію.</summary>
    /// <param name="line">Позиція.</param>
    public virtual void AddLine(LegacyLine line) => Lines.Add(line);
}
