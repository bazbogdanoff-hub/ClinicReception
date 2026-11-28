using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

/// <summary>Дублер сховища: тримає записи в пам'яті й рахує збереження.</summary>
internal sealed class FakeAppointmentRepository : IAppointmentRepository
{
    private readonly Dictionary<int, Appointment> _items = new();

    public int SaveCalls { get; private set; }

    public void Add(Appointment appointment) => _items.Add(appointment.Id, appointment);

    public Appointment? GetById(int id) => _items.GetValueOrDefault(id);

    public IReadOnlyList<Appointment> GetAll() => _items.Values.ToList();

    public void Save() => SaveCalls++;
}
