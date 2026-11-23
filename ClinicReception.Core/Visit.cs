using System;
using System.Collections.Generic;
using System.Linq;

namespace ClinicReception.Core;

// клас
public class Visit
{
    private List<string[]> _lines = new List<string[]>();
    private int _status = 0; // 0-призн,1-підтв,2-проведено,3-скасов

    // public string prim; // примітка, поки не треба

    // конструктор
    public Visit(string id, string patientName)
    {
        Id = id; // ставимо id
        PatientName = patientName; // ставимо patientName
        CreatedAt = DateTime.Now; // ставимо дату
    }

    public string Id { get; private set; }

    public string PatientName { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // пошук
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

    // метод додавання
    public void AddItem(string serviceCode, int quantity, decimal unitPrice)
    {
        string[] line = new string[3];
        line[0] = serviceCode;
        line[1] = quantity.ToString();
        line[2] = unitPrice.ToString();
        _lines.Add(line); // додаємо line у _lines
    }

    // CalculateTotal
    public decimal CalculateTotal(bool isRegularPatient)
    {
        decimal total = 0;
        int lineCount = 0;
        for (int i = 0; i < _lines.Count; i++)
        {
            int quantity = int.Parse(_lines[i][1]);
            decimal unitPrice = decimal.Parse(_lines[i][2]);
            total = total + (quantity * unitPrice); // додаємо до суми
            lineCount = lineCount + 1; // збільшуємо lineCount на одиницю
        }

        // if (total > 500) { total = total - 50; } // стара знижка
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

        total = total + (total * 0.2m);
        return Math.Round(total, 2); // повертаємо total
    }

    // міняємо статус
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

        return false; // не можна
    }

    // перевірка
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

    // звіт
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
        return report; // повертаємо report
    }
}
