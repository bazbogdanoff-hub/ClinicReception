namespace ClinicReception.Core.Legacy;

/// <summary>Старий клас, який рахує, зберігає, сповіщає і звітує.</summary>
public class AppointmentManager
{
    private readonly FileAppointmentStore _store = new FileAppointmentStore();

    private readonly SmtpMailer _mailer = new SmtpMailer();

    /// <summary>Оформлює запис.</summary>
    /// <param name="appointment">Запис.</param>
    /// <param name="customerType">Тип клієнта.</param>
    /// <returns>Сума запису.</returns>
    public decimal Place(LegacyAppointment appointment, string customerType)
    {
        decimal total = 0m;
        foreach (LegacyLine line in appointment.Lines)
        {
            total += line.UnitPrice * line.Quantity;
        }

        if (customerType == "regular")
        {
            total *= 0.95m;
        }
        else if (customerType == "vip")
        {
            total *= 0.90m;
        }
        else if (customerType == "staff")
        {
            total *= 0.70m;
        }

        if (total > 1000m)
        {
            total -= 50m;
        }

        appointment.Total = total;
        appointment.Status = 1;
        _store.SaveToFile(appointment, "orders.json");
        _mailer.Send(appointment.Email, "Order " + appointment.Id, string.Empty + total);
        return total;
    }

    /// <summary>Будує CSV-звіт, пише його у файл і на консоль.</summary>
    /// <param name="appointments">Записи.</param>
    /// <returns>Текст звіту.</returns>
    public string BuildCsvReport(List<LegacyAppointment> appointments)
    {
        string text = "id;total;status" + Environment.NewLine;
        foreach (LegacyAppointment o in appointments)
        {
            text += o.Id + ";" + o.Total + ";" + o.Status;
        }

        File.WriteAllText("report.csv", text);
        Console.WriteLine("Звіт збережено");
        return text;
    }

    /// <summary>Переносить запис в архів.</summary>
    /// <param name="appointment">Запис.</param>
    public void Archive(LegacyAppointment appointment)
    {
        LegacyAppointment archived = new ArchivedAppointment(appointment.Id);
        foreach (LegacyLine line in appointment.Lines)
        {
            archived.AddLine(line);
        }

        _store.SaveToFile(archived, "archive.json");
    }
}
