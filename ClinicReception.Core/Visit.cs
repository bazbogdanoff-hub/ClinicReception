using System;
using System.Collections.Generic;
using System.Linq;

namespace ClinicReception.Core;

/// <summary>Запис пацієнта на прийом із переліком наданих послуг.</summary>
public class Visit
{
    private List<string[]> _lines = new List<string[]>();

    // стан зберігаємо числом: 0 призначено, 1 підтверджено, 2 проведено, 3 скасовано
    private int _status = 0;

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
        line[1] = quantity.ToString();
        line[2] = unitPrice.ToString();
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
            int quantity = int.Parse(_lines[i][1]);
            decimal unitPrice = decimal.Parse(_lines[i][2]);
            total = total + (quantity * unitPrice);
            lineCount = lineCount + 1;
        }

        // знижки не сумуються: діє лише одна, тому else if
        if (isRegularPatient == true && total > 1000)
        {
            total = total * 0.9m;
        }
        else if (total > 5000)
        {
            total = total * 0.85m;
        }
        else
        {
            total = total;
        }

        if (lineCount > 10)
        {
            total = total - 100;
        }

        if (total < 0)
        {
            total = 0;
        }

        // ПДВ 20 %
        total = total + (total * 0.2m);
        return Math.Round(total, 2);
    }

    /// <summary>Змінює статус запису, якщо перехід дозволений.</summary>
    /// <param name="newStatus">Новий статус (1, 2 або 3).</param>
    /// <returns><c>true</c>, якщо статус змінено.</returns>
    public bool TryChangeStatus(int newStatus)
    {
        if (_status == 0 && newStatus == 1)
        {
            _status = 1;
            return true;
        }

        if (_status == 1 && newStatus == 2)
        {
            _status = 2;
            return true;
        }

        if (_status == 0 && newStatus == 3)
        {
            _status = 3;
            return true;
        }

        return false;
    }

    /// <summary>Перевіряє, чи запис заповнений коректно.</summary>
    /// <returns><c>true</c>, якщо запис коректний.</returns>
    public bool IsValid()
    {
        if (Id != null
            && Id != string.Empty
            && PatientName != null
            && PatientName.Length > 2
            && _lines.Count > 0
            && _lines.Count < 100
            && _status >= 0
            && _status <= 3)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>Формує текстовий звіт по записі.</summary>
    /// <returns>Рядки з послугами та підсумок.</returns>
    public string BuildReport()
    {
        string report = string.Empty;
        for (int i = 0; i < _lines.Count; i++)
        {
            report = report
                + "Послуга: " + _lines[i][0]
                + "; кількість: " + _lines[i][1]
                + "; ціна: " + _lines[i][2]
                + "; сума: " + (int.Parse(_lines[i][1]) * decimal.Parse(_lines[i][2]))
                + "\n";
        }

        report = report + "Разом: " + CalculateTotal(false) + "\n";
        return report;
    }
}
