using System.Text;

namespace ClinicReception.Legacy;

public sealed class ReportBuilder
{
    public string Build(AppointmentRequest request, decimal discount, decimal shipping,
        decimal total)
    {
        var currency = request.Currency;
        var text = new StringBuilder();
        text.Append("Документ #").Append(request.AppointmentId).Append('\n');
        text.Append("Клієнт: ").Append(request.Patient.Name).Append('\n');
        foreach (var it in request.Items!)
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
