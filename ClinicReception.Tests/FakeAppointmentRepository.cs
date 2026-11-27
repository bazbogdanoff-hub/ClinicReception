using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

/// <summary>Фейк: просте сховище в пам'яті, яке ще й рахує, скільки разів у нього додавали.</summary>
internal sealed class FakeAppointmentRepository : IAppointmentRepository
{
    private readonly Dictionary<int, Appointment> _items = new();

    /// <summary>Скільки разів додавали запис.</summary>
    public int AddCalls { get; private set; }

    /// <inheritdoc />
    public void Add(Appointment appointment)
    {
        AddCalls++;
        _items[appointment.Id] = appointment;
    }

    /// <inheritdoc />
    public Appointment? GetById(int id) => _items.GetValueOrDefault(id);

    /// <inheritdoc />
    public IReadOnlyList<Appointment> GetAll() => _items.Values.ToList();
}
