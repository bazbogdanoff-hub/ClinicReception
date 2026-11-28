using System.Globalization;
using System.Text;
using ClinicReception.App;
using ClinicReception.Core;
using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Infrastructure;
using Microsoft.Extensions.Logging;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.WriteLine($"ClinicReception v{VersionInfo.Current()}");

string folder = args.Length > 0 ? args[0] : "data";
using var logs = LoggerFactory.Create(builder =>
    builder.AddProvider(new FileLoggerProvider("clinic.log", TimeProvider.System)));
var log = logs.CreateLogger("Program");
try
{
    var io = new ConsoleIo(Console.In, Console.Out);
    Compose(folder, io, logs, TimeProvider.System).Run();
    return 0;
}
catch (Exception ex) when (ex is IOException or InvalidDataException)
{
    log.LogError(ex, "Не прочитано дані з теки {Folder}", folder);
    Console.WriteLine($"Не вдалося прочитати дані: {ex.Message}");
    return 1;
}
catch (Exception ex)
{
    // Єдине широке перехоплення: верхній рівень.
    log.LogCritical(ex, "Непередбачений збій");
    Console.WriteLine("Внутрішня помилка, деталі в clinic.log");
    return 2;
}

// Композиційний корінь: тільки тут створюються конкретні класи.
static Menu Compose(string folder, ConsoleIo io, ILoggerFactory logs, TimeProvider clock)
{
    var repository = new JsonAppointmentRepository(Path.Combine(folder, "appointments.json"));
    var data = new ClinicData(repository, new JsonClinicDirectory(folder));
    var hours = WorkingHours.Standard;
    var pricing = new VisitPricing(new RegularPricingPolicy());
    var printer = new AppointmentPrinter(io, pricing);
    var booking = new BookingService(
        data, new FreeSlotFinder(hours), clock, logs.CreateLogger<BookingService>());
    var visits = new VisitService(repository, clock, logs.CreateLogger<VisitService>());
    var items = Items(
        new BookingScreens(io, booking, printer),
        new VisitScreens(io, visits, printer),
        new ReportScreens(io, new QueryService(data, hours, clock), data.Directory));
    return new Menu(io, items, logs.CreateLogger<Menu>());
}

static List<MenuItem> Items(BookingScreens booking, VisitScreens visit, ReportScreens report) =>
[
    new("1", "Записати пацієнта", booking.Book),
    new("2", "Перенести запис", booking.Reschedule),
    new("3", "Скасувати запис", visit.Cancel),
    new("4", "Підтвердити запис", visit.Confirm),
    new("5", "Додати позицію", visit.AddItem),
    new("6", "Прийом проведено", visit.Complete),
    new("7", "Пацієнт не прийшов", visit.NoShow),
    new("8", "Записи пацієнта", report.ByPatient),
    new("9", "Записи лікаря за день", report.ByDoctorDay),
    new("10", "Завантаження лікаря за день", report.Load),
    new("11", "Лікарі", report.Doctors),
];
