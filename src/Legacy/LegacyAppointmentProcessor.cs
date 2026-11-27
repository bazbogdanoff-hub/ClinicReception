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

    public string Describe()
    {
        string s = Name.Trim().ToUpper();
        if (Kind == PatientKind.Vip) s += " [VIP]";
        if (DoneCount > PricingRules.LoyalVisits) s += " [ЛОЯЛЬНИЙ]";
        s += " <" + Email.ToLower() + ">";
        int years = DateTime.Now.Year - SinceUtc.Year;
        s += " стаж " + years;
        return s;
    }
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
    private readonly List<string> _log = new();
    private readonly DiscountPolicy _discounts = new();
    private readonly ShippingPolicy _shipping = new();
    private readonly ReportBuilder _report = new();

    public string Handle(AppointmentRequest request)
    {
        var error = Validate(request);
        if (error is not null) return error;

        var items = request.Items!;
        var patient = request.Patient;

        _log.Add("ok " + request.AppointmentId);

        decimal subtotal = Subtotal(items);
        decimal discount = _discounts.For(subtotal, patient.Kind, patient.DoneCount);
        decimal ship = _shipping.For(subtotal - discount);
        decimal total = subtotal - discount + ship;

        string txt = _report.Build(request.AppointmentId, patient.Name, items, request.Currency,
            discount, ship, total);

        if (request.SendMail)
        {
            _log.Add("mail -> " + patient.Email);
        }

        return txt;
    }

    private static string? Validate(AppointmentRequest request)
    {
        if (request.Items is null) return "ERR: null";
        if (request.Items.Count == 0) return "ERR: empty";
        if (request.State is not (AppointmentState.New or AppointmentState.Paid))
            return "ERR: state";
        var mail = request.Patient.Email;
        if (mail is null || !mail.Contains("@")) return "ERR: mail";
        return null;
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

    public string DumpLog()
    {
        string r = "";
        foreach (var l in _log) r += l + "\n";
        return r;
    }
}
