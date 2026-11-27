using System;
using System.Collections.Generic;

namespace ClinicReception.Legacy;

public class Patient
{
    public int Id;
    public string Name = "";
    public string Email = "";
    public PatientKind Kind = PatientKind.Regular;
    public int DoneCount;
    public DateTime SinceUtc;
}

public class VisitLine
{
    public string Code = "";
    public int Qty;
    public decimal Price;
    public string Group = "";
}

public class LegacyAppointmentProcessor
{
    private decimal _tmpSum;
    private decimal _tmpDiscount;
    private readonly List<string> _log = new();
    private readonly DiscountPolicy _discounts = new();
    private readonly ShippingPolicy _shipping = new();
    private readonly ReportBuilder _report = new();

    public string Handle(int appointmentId, int patientId,
        string patientName, string? patientMail,
        PatientKind patientKind, int patientDone,
        List<VisitLine>? items, AppointmentState state,
        string currency, DateTime createdAt, bool sendMail)
    {
        if (items is null) return "ERR: null";
        if (items.Count == 0) return "ERR: empty";
        if (state is not (AppointmentState.New or AppointmentState.Paid)) return "ERR: state";
        if (patientMail is null || !patientMail.Contains("@")) return "ERR: mail";

        _log.Add("ok " + appointmentId);

        _tmpSum = Subtotal(items);
        _tmpDiscount = _discounts.For(_tmpSum, patientKind, patientDone);
        decimal ship = _shipping.For(_tmpSum - _tmpDiscount);
        decimal total = _tmpSum - _tmpDiscount + ship;

        string txt = _report.Build(appointmentId, patientName, items, currency,
            _tmpDiscount, ship, total);

        if (sendMail)
        {
            _log.Add("mail -> " + patientMail);
        }

        return txt;
    }

    private static decimal Subtotal(List<VisitLine> items)
    {
        decimal sum = 0m;
        foreach (var it in items) sum += it.Qty * it.Price;
        return sum;
    }

    public decimal Preview(PatientKind patientKind, int patientDone,
        List<VisitLine> items)
    {
        decimal subtotal = Subtotal(items);
        decimal payable = subtotal - _discounts.For(subtotal, patientKind, patientDone);
        return payable + _shipping.For(payable);
    }

    public string DescribeClient(Patient c)
    {
        string s = c.Name.Trim().ToUpper();
        if (c.Kind == PatientKind.Vip) s += " [VIP]";
        if (c.DoneCount > PricingRules.LoyalVisits) s += " [ЛОЯЛЬНИЙ]";
        s += " <" + c.Email.ToLower() + ">";
        int years = DateTime.Now.Year - c.SinceUtc.Year;
        s += " стаж " + years;
        return s;
    }

    public string DumpLog()
    {
        string r = "";
        foreach (var l in _log) r += l + "\n";
        return r;
    }
}
