using System.Text;
using ClinicReception.App;
using ClinicReception.Core;
using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Billing;
using ClinicReception.Core.Data;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Errors;
using ClinicReception.Core.Notifications;
using ClinicReception.Core.Pricing;
using ClinicReception.Core.Reporting;
using ClinicReception.Core.Services;
using Microsoft.Extensions.Logging;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine($"ClinicReception v{VersionInfo.Current()}");

using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddSimpleConsole(options =>
    {
        options.TimestampFormat = "HH:mm:ss ";
        options.IncludeScopes = true;
    });
    builder.SetMinimumLevel(LogLevel.Debug);
});
ILogger log = loggerFactory.CreateLogger("ClinicReception.App");

try
{
    using FileAuditLog? audit = OpenAudit("audit.log", log);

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

    var repository = new InMemoryAppointmentRepository();
    var policies = new Dictionary<string, IPricingPolicy>
    {
        ["regular"] = new DiscountPricingPolicy(0.05m),
        ["vip"] = new DiscountPricingPolicy(0.10m),
        ["staff"] = new DiscountPricingPolicy(0.30m),
    };
    IPricingPolicy pricing = policies.GetValueOrDefault("regular", new RegularPricingPolicy());
    INotifier notifier = new TextWriterNotifier(Console.Out);
    var service = new AppointmentService(
        repository,
        pricing,
        notifier,
        loggerFactory.CreateLogger<AppointmentService>());
    var appointment = new Appointment(
        1,
        1,
        "D-01",
        new DateTimeOffset(2026, 3, 12, 10, 0, 0, TimeSpan.Zero));
    appointment.AddItem(new VisitItem("SRV-1", 2, 250m));
    service.Place(appointment);
    Audit(audit, log, "place", appointment.Id);
    Console.WriteLine($"Сума: {service.TotalOf(appointment):0.00}");
    string csv = AppointmentCsvReport.BuildCsv(repository.GetAll(), service.TotalOf);
    Console.Write(csv);
    try
    {
        CsvExport.Save("appointments.csv", csv);
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        Console.WriteLine("Не вдалося зберегти CSV");
        log.LogError(ex, "Не збережено {Path}", "appointments.csv");
    }

    Console.WriteLine($"Додавання позиції до запису {appointment.Id} (порожній ввід коду — вихід)");
    while (true)
    {
        Console.Write("Код послуги: ");
        string? code = Console.ReadLine();
        if (string.IsNullOrEmpty(code))
        {
            break;
        }

        Console.Write("Кількість: ");
        string? quantity = Console.ReadLine();
        Console.Write("Ціна: ");
        string? price = Console.ReadLine();

        var parsed = VisitItemParser.Parse(code, quantity, price);
        if (!parsed.IsSuccess)
        {
            log.LogWarning("Відхилено ввід позиції: {Reason}", parsed.Error);
            Console.WriteLine($"Помилка вводу: {parsed.Error}");
            continue;
        }

        service.AddItem(appointment.Id, parsed.Value!);
        Audit(audit, log, "add-item", appointment.Id);
        Console.WriteLine($"Додано. Сума: {service.TotalOf(appointment):0.00}");
        break;
    }

    return 0;
}
catch (DomainRuleException ex)
{
    log.LogWarning("Правило {Rule}: {Message}", ex.Rule, ex.Message);
    return 1;
}
catch (Exception ex)
{
    // Єдине широке перехоплення в застосунку: верхній рівень.
    Console.Error.WriteLine("Внутрішня помилка");
    log.LogCritical(ex, "Непередбачений збій");
    return 2;
}

// Збої середовища (docs/errors.md, рядки 7-9): повідомити, залогувати, працювати далі.
static FileAuditLog? OpenAudit(string path, ILogger log)
{
    try
    {
        return new FileAuditLog(path);
    }
    catch (IOException ex)
    {
        Console.WriteLine("Журнал аудиту недоступний");
        log.LogError(ex, "Не відкрито журнал {Path}", path);
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine("Немає прав на запис журналу");
        log.LogError(ex, "Немає доступу до {Path}", path);
    }

    return null;
}

static void Audit(FileAuditLog? audit, ILogger log, string operation, int documentId)
{
    try
    {
        audit?.Write(operation, documentId);
    }
    catch (IOException ex)
    {
        Console.WriteLine("Не вдалося записати аудит");
        log.LogError(ex, "Збій аудиту {Operation}, {AppointmentId}", operation, documentId);
    }
}
