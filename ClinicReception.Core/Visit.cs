using System.Globalization;

namespace ClinicReception.Core;

/// <summary>Запис пацієнта на прийом із переліком наданих послуг.</summary>
public class Visit
{
    /// <summary>Ставка ПДВ.</summary>
    public const decimal VatRate = 0.2m;

    private const decimal RegularDiscountThreshold = 1000m;
    private const decimal RegularDiscountFactor = 0.9m;
    private const decimal BulkDiscountThreshold = 5000m;
    private const decimal BulkDiscountFactor = 0.85m;
    private const int ManyLinesCount = 10;
    private const decimal ManyLinesDiscount = 100m;
    private const int MaxLinesCount = 100;
    private const int MinPatientNameLength = 2;

    private const int StatusScheduled = 0;
    private const int StatusConfirmed = 1;
    private const int StatusCompleted = 2;
    private const int StatusCancelled = 3;

    private readonly List<string[]> _lines = new List<string[]>();

    private int _status;

    /// <summary>Створює запис на прийом.</summary>
    /// <param name="id">Номер запису.</param>
    /// <param name="patientName">Прізвище пацієнта.</param>
    public Visit(string id, string patientName)
    {
        Id = id;
        PatientName = patientName;
        CreatedAt = DateTime.Now;
    }

    /// <summary>Номер запису.</summary>
    public string Id { get; private set; }

    /// <summary>Прізвище пацієнта.</summary>
    public string PatientName { get; private set; }

    /// <summary>Час створення запису.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Шукає запис за номером.</summary>
    /// <param name="visits">Список записів.</param>
    /// <param name="visitId">Номер запису.</param>
    /// <returns>Знайдений запис або <c>null</c>.</returns>
    public static Visit? FindById(List<Visit> visits, string visitId)
    {
        ArgumentNullException.ThrowIfNull(visits);
        for (int i = 0; i < visits.Count; i++)
        {
            if (visits[i].Id == visitId)
            {
                return visits[i];
            }
        }

        return null;
    }

    /// <summary>Додає послугу до запису.</summary>
    /// <param name="serviceCode">Код послуги.</param>
    /// <param name="quantity">Кількість.</param>
    /// <param name="unitPrice">Ціна за одиницю.</param>
    public void AddItem(string serviceCode, int quantity, decimal unitPrice)
    {
        string[] line = new string[3];
        line[0] = serviceCode;
        line[1] = quantity.ToString(CultureInfo.CurrentCulture);
        line[2] = unitPrice.ToString(CultureInfo.CurrentCulture);
        _lines.Add(line);
    }

    /// <summary>Рахує вартість прийому зі знижками й ПДВ.</summary>
    /// <param name="isRegularPatient">Чи є пацієнт постійним.</param>
    /// <returns>Сума до сплати, округлена до копійок.</returns>
    public decimal CalculateTotal(bool isRegularPatient)
    {
        decimal total = 0;
        int lineCount = 0;
        for (int i = 0; i < _lines.Count; i++)
        {
            int quantity = int.Parse(_lines[i][1], CultureInfo.CurrentCulture);
            decimal unitPrice = decimal.Parse(_lines[i][2], CultureInfo.CurrentCulture);
            total = total + (quantity * unitPrice);
            lineCount = lineCount + 1;
        }

        // знижки не сумуються: діє лише одна, тому else if
        if (isRegularPatient && total > RegularDiscountThreshold)
        {
            total = total * RegularDiscountFactor;
        }
        else if (total > BulkDiscountThreshold)
        {
            total = total * BulkDiscountFactor;
        }

        if (lineCount > ManyLinesCount)
        {
            total = total - ManyLinesDiscount;
        }

        if (total < 0)
        {
            total = 0;
        }

        total = total + (total * VatRate);
        return Math.Round(total, 2);
    }

    /// <summary>Змінює статус запису, якщо перехід дозволений.</summary>
    /// <param name="newStatus">Новий статус (1, 2 або 3).</param>
    /// <returns><c>true</c>, якщо статус змінено.</returns>
    public bool TryChangeStatus(int newStatus)
    {
        if (_status == StatusScheduled && newStatus == StatusConfirmed)
        {
            _status = StatusConfirmed;
            return true;
        }

        if (_status == StatusConfirmed && newStatus == StatusCompleted)
        {
            _status = StatusCompleted;
            return true;
        }

        if (_status == StatusScheduled && newStatus == StatusCancelled)
        {
            _status = StatusCancelled;
            return true;
        }

        return false;
    }

    /// <summary>Перевіряє, чи запис заповнений коректно.</summary>
    /// <returns><c>true</c>, якщо запис коректний.</returns>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Id)
            && PatientName != null
            && PatientName.Length > MinPatientNameLength
            && _lines.Count > 0
            && _lines.Count < MaxLinesCount
            && _status >= StatusScheduled
            && _status <= StatusCancelled;
    }

    /// <summary>Формує текстовий звіт по записі.</summary>
    /// <returns>Рядки з послугами та підсумок.</returns>
    public string BuildReport()
    {
        string report = string.Empty;
        for (int i = 0; i < _lines.Count; i++)
        {
            int quantity = int.Parse(_lines[i][1], CultureInfo.CurrentCulture);
            decimal unitPrice = decimal.Parse(_lines[i][2], CultureInfo.CurrentCulture);
            report = report
                + "Послуга: " + _lines[i][0]
                + "; кількість: " + _lines[i][1]
                + "; ціна: " + _lines[i][2]
                + "; сума: " + (quantity * unitPrice)
                + "\n";
        }

        report = report + "Разом: " + CalculateTotal(false) + "\n";
        return report;
    }
}
