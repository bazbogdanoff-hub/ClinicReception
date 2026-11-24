namespace ClinicReception.Core.Legacy;

/// <summary>Успадкований розрахунок рахунку за прийом в одному методі.</summary>
public static class LegacyProcessor
{
    /// <summary>Перевіряє запис, рахує суму до сплати, змінює стан і друкує звіт.</summary>
    /// <param name="visitId">Номер запису.</param>
    /// <param name="patientName">Прізвище пацієнта.</param>
    /// <param name="patientEmail">Пошта пацієнта.</param>
    /// <param name="isRegular">Чи є пацієнт постійним.</param>
    /// <param name="lines">Послуги в записі.</param>
    /// <param name="createdAt">Дата створення запису.</param>
    /// <param name="promoCode">Код знижки.</param>
    /// <param name="status">Поточний стан запису.</param>
    /// <param name="printToConsole">Чи друкувати звіт.</param>
    /// <param name="registrationFee">Реєстраційний збір.</param>
    /// <param name="newStatus">Стан після розрахунку.</param>
    /// <returns>Сума до сплати або -1 у разі помилки.</returns>
    public static decimal Process(
        int visitId,
        string patientName,
        string patientEmail,
        bool isRegular,
        List<ServiceLine> lines,
        DateOnly createdAt,
        string promoCode,
        string status,
        bool printToConsole,
        decimal registrationFee,
        out string newStatus)
    {
        newStatus = status;
        decimal total = 0;
        if (visitId <= 0)
        {
            Console.WriteLine("Помилка: номер запису");
            return -1;
        }

        if (patientName == null || patientName == string.Empty)
        {
            Console.WriteLine("Помилка: немає пацієнта");
            return -1;
        }

        if (patientEmail == null || !patientEmail.Contains('@'))
        {
            Console.WriteLine("Помилка: пошта пацієнта");
            return -1;
        }

        if (lines == null || lines.Count == 0)
        {
            Console.WriteLine("Помилка: немає послуг");
            return -1;
        }

        if (status != "Scheduled" && status != "Confirmed" &&
            status != "Completed" && status != "Missed")
        {
            Console.WriteLine("Помилка: невідомий стан");
            return -1;
        }

        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Quantity <= 0)
            {
                Console.WriteLine("Помилка: кількість");
                return -1;
            }

            if (lines[i].UnitPrice < 0)
            {
                Console.WriteLine("Помилка: ціна");
                return -1;
            }

            decimal sum = lines[i].Quantity * lines[i].UnitPrice;
            if (lines[i].Quantity >= 10)
            {
                sum = sum * 0.95m;
            }

            total = total + sum;
        }

        if (isRegular)
        {
            total = total * 0.93m;
        }

        if (total > 5000)
        {
            total = total * 0.9m;
        }
        else if (total > 2000)
        {
            total = total * 0.95m;
        }

        if (promoCode == "SALE10")
        {
            total = total - (total * 0.1m);
        }
        else if (promoCode == "MINUS200" && total > 1000)
        {
            total = total - 200;
        }

        if (createdAt.DayOfWeek == DayOfWeek.Sunday)
        {
            total = total * 0.98m;
        }

        if (total < 1000)
        {
            total = total + registrationFee;
        }

        if (total < 0)
        {
            total = 0;
        }

        total = Math.Round(total, 2);

        if (status == "Scheduled" && total > 0)
        {
            newStatus = "Confirmed";
        }
        else if (status == "Confirmed")
        {
            newStatus = "Completed";
        }
        else if (status == "Missed")
        {
            newStatus = "Missed";
            total = 0;
        }

        if (printToConsole)
        {
            Console.WriteLine("Запис № " + visitId);
            Console.WriteLine("Пацієнт: " + patientName);
            Console.WriteLine("Пошта: " + patientEmail);
            for (int i = 0; i < lines.Count; i++)
            {
                Console.WriteLine(lines[i].Code + " x " + lines[i].Quantity);
            }

            Console.WriteLine("Разом: " + total);
            Console.WriteLine("Стан: " + newStatus);
        }

        return total;
    }
}
