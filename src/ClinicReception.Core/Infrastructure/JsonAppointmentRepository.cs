using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Infrastructure;

/// <summary>Сховище записів у файлі JSON.</summary>
public sealed class JsonAppointmentRepository : IAppointmentRepository
{
    private readonly string _path;

    private readonly Dictionary<int, Appointment> _items = new();

    /// <summary>Читає записи; якщо файлу немає, список порожній.</summary>
    /// <param name="path">Шлях до файлу.</param>
    public JsonAppointmentRepository(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _path = path;
        if (File.Exists(path))
        {
            _items = Load(path);
        }
    }

    /// <inheritdoc />
    public void Add(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        _items.Add(appointment.Id, appointment);
    }

    /// <inheritdoc />
    public Appointment? GetById(int id) => _items.GetValueOrDefault(id);

    /// <inheritdoc />
    public IReadOnlyList<Appointment> GetAll() => _items.Values.ToList();

    /// <inheritdoc />
    public void Save() =>
        JsonFile.Write(_path, _items.Values.Select(AppointmentRecord.From).ToList());

    private static Dictionary<int, Appointment> Load(string path)
    {
        var records = JsonFile.Read<List<AppointmentRecord>>(path);
        try
        {
            return records.Select(r => r.ToAppointment()).ToDictionary(a => a.Id);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidDataException($"Файл {path} містить неправильні записи.", ex);
        }
    }
}
