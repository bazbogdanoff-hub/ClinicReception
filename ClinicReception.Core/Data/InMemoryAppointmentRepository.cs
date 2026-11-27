using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Data;

/// <summary>Сховище записів у пам'яті з пошуком за номером.</summary>
public sealed class InMemoryAppointmentRepository : IAppointmentRepository
{
    private readonly Dictionary<int, Appointment> _appointments = new();

    /// <inheritdoc />
    public void Add(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        if (!_appointments.TryAdd(appointment.Id, appointment))
        {
            throw new InvalidOperationException($"Запис {appointment.Id} уже є у сховищі.");
        }
    }

    /// <inheritdoc />
    public Appointment? GetById(int id) => _appointments.GetValueOrDefault(id);

    /// <inheritdoc />
    public IReadOnlyList<Appointment> GetAll() => _appointments.Values.ToList();
}
