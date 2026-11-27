using System.Text;

namespace ClinicReception.Legacy;

public sealed class ReportBuilder
{
    public string Build(int appointmentId, string patientName, List<VisitLine> items,
        string currency, decimal discount, decimal shipping, decimal total)
    {
        var text = new StringBuilder();
        text.Append("Документ #").Append(appointmentId).Append('\n');
        text.Append("Клієнт: ").Append(patientName).Append('\n');
        foreach (var it in items)
        {
            text.Append(it.Code).Append(" x").Append(it.Qty).Append(" = ")
                .Append((it.Qty * it.Price).ToString("0.00"))
                .Append(' ').Append(currency).Append('\n');
        }

        text.Append(Money("Знижка", discount, currency));
        text.Append(Money("Доставка", shipping, currency));
        text.Append(Money("Разом", total, currency));
        return text.ToString();
    }

    private static string Money(string label, decimal value, string currency) =>
        label + ": " + value.ToString("0.00") + " " + currency + "\n";
}
