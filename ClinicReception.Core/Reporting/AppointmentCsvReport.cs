using System.Globalization;
using System.Text;
using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Reporting;

/// <summary>Формування CSV-звіту по записах без запису у файл чи консоль.</summary>
public static class AppointmentCsvReport
{
    /// <summary>Складає CSV з номером, сумою та станом кожного запису.</summary>
    /// <param name="appointments">Записи.</param>
    /// <param name="totalOf">Як рахувати суму запису.</param>
    /// <returns>Текст CSV.</returns>
    public static string BuildCsv(
        IReadOnlyList<Appointment> appointments,
        Func<Appointment, decimal> totalOf)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(totalOf);
        StringBuilder text = new();
        text.AppendLine("id;total;status");
        foreach (Appointment appointment in appointments)
        {
            text.AppendLine(
                CultureInfo.InvariantCulture,
                $"{appointment.Id};{totalOf(appointment):0.00};{appointment.Status}");
        }

        return text.ToString();
    }
}
