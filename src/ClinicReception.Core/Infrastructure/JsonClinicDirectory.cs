using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Infrastructure;

/// <summary>Довідники з файлів doctors.json і patients.json.</summary>
public sealed class JsonClinicDirectory : IClinicDirectory
{
    private readonly Dictionary<int, Patient> _patients;

    /// <summary>Читає довідники.</summary>
    /// <param name="folder">Тека з даними.</param>
    public JsonClinicDirectory(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Doctors = JsonFile.Read<List<Doctor>>(Path.Combine(folder, "doctors.json"));
        _patients = JsonFile.Read<List<Patient>>(Path.Combine(folder, "patients.json"))
            .ToDictionary(p => p.Id);
    }

    /// <inheritdoc />
    public IReadOnlyList<Doctor> Doctors { get; }

    /// <inheritdoc />
    public Doctor? FindDoctor(string code) => Doctors.FirstOrDefault(d => d.Code == code);

    /// <inheritdoc />
    public Patient? FindPatient(int id) => _patients.GetValueOrDefault(id);
}
