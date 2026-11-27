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
        _tmpDiscount = DiscountOf(_tmpSum, patientKind, patientDone);
        decimal ship = ShippingOf(_tmpSum - _tmpDiscount);
        decimal total = _tmpSum - _tmpDiscount + ship;

        string txt = "Документ #" + appointmentId + "\n";
        txt += "Клієнт: " + patientName + "\n";
        for (int i = 0; i < items.Count; i++)
        {
            txt += items[i].Code + " x" + items[i].Qty + " = " +
                (items[i].Qty * items[i].Price)
                .ToString("0.00") + " " + currency + "\n";
        }

        txt += "Знижка: " + _tmpDiscount.ToString("0.00") +
            " " + currency + "\n";
        txt += "Доставка: " + ship.ToString("0.00") +
            " " + currency + "\n";
        txt += "Разом: " + total.ToString("0.00") +
            " " + currency + "\n";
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

    private static decimal DiscountOf(decimal subtotal, PatientKind kind, int done)
    {
        decimal rate = 0m;
        if (kind == PatientKind.Vip) rate = PricingRules.VipRate;
        else if (kind == PatientKind.Staff) rate = PricingRules.StaffRate;
        else if (done > PricingRules.LoyalVisits) rate = PricingRules.LoyalRate;
        return Math.Min(subtotal * rate, PricingRules.MaxDiscount);
    }

    private static decimal ShippingOf(decimal payable) =>
        payable < PricingRules.FreeShippingFrom ? PricingRules.ShippingCost : 0m;

    public decimal Preview(PatientKind patientKind, int patientDone,
        List<VisitLine> items)
    {
        decimal subtotal = Subtotal(items);
        decimal payable = subtotal - DiscountOf(subtotal, patientKind, patientDone);
        return payable + ShippingOf(payable);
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
