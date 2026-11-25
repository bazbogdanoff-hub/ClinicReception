using System.Text;
using ClinicReception.Core;
using ClinicReception.Core.Billing;
using ClinicReception.Core.Reporting;

Console.OutputEncoding = Encoding.UTF8;

var visit = new Visit("A-1001", "Іваненко");
visit.AddItem("SRV-1", 3, 250m);
visit.AddItem("SRV-2", 12, 90m);
Console.WriteLine(visit.CalculateTotal(false));
Console.WriteLine(visit.CalculateTotal(true));
Console.WriteLine(visit.IsValid());
Console.WriteLine(visit.TryChangeStatus(1));
Console.Write(visit.BuildReport());

var request = new BillingRequest(
    VisitId: 1001,
    Patient: new PatientInfo("Іваненко", "i@ex.com", true),
    Lines: new List<ServiceLine>
    {
        new() { Code = "SRV-1", Quantity = 12, UnitPrice = 100m },
        new() { Code = "SRV-2", Quantity = 1, UnitPrice = 250m },
    },
    CreatedAt: new DateOnly(2026, 3, 10),
    PromoCode: null,
    Status: BillingStatus.Scheduled,
    RegistrationFee: 60m);
BillingResult result = VisitTotalCalculator.Calculate(request);
string report = VisitReport.TextOf(request, result);
new VisitReportPrinter(Console.Out).Print(report);
