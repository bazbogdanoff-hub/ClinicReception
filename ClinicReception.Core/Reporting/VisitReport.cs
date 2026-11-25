using System.Globalization;
using System.Text;
using ClinicReception.Core.Billing;

namespace ClinicReception.Core.Reporting;

/// <summary>Формування тексту звіту по рахунку.</summary>
public static class VisitReport
{
    /// <summary>Складає текст звіту, нічого не виводячи.</summary>
    /// <param name="request">Запит на розрахунок.</param>
    /// <param name="result">Результат розрахунку.</param>
    /// <returns>Текст звіту.</returns>
    public static string TextOf(BillingRequest request, BillingResult result)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(result);
        CultureInfo culture = CultureInfo.InvariantCulture;
        StringBuilder text = new();
        text.AppendLine(culture, $"Запис № {request.VisitId}");
        text.AppendLine(culture, $"Пацієнт: {request.Patient.Name}");
        foreach (ServiceLine line in request.Lines)
        {
            text.AppendLine(culture, $"{line.Code} x {line.Quantity}");
        }

        text.AppendLine(culture, $"Разом: {result.Total:F2}");
        text.AppendLine(culture, $"Стан: {result.Status}");
        return text.ToString();
    }
}
