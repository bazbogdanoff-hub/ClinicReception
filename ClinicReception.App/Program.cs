using System.Globalization;
using System.Text;
using ClinicReception.Core.Domain;

Console.OutputEncoding = Encoding.UTF8;

Appointment appointment = new()
{
    Id = 1,
    PatientId = 10,
    DoctorCode = "DOC-001",
    ScheduledAt = DateTimeOffset.Now,
};

appointment.AddItem(new VisitItem
{
    ServiceCode = "SRV-001",
    Quantity = 1,
    UnitPrice = 450.00m,
});
appointment.AddItem(new VisitItem
{
    ServiceCode = "SRV-002",
    Quantity = 2,
    UnitPrice = 120.50m,
});

string total = appointment.Total()
    .ToString("F2", CultureInfo.InvariantCulture);

Console.WriteLine($"Запис #{appointment.Id}");
Console.WriteLine($"Стан: {appointment.Status}");
Console.WriteLine($"Позицій: {appointment.Items.Count}");
Console.WriteLine($"Сума: {total}");
