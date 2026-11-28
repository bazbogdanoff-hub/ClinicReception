using ClinicReception.Core.Application;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

/// <summary>Дублер довідників: один лікар D-01 і пацієнти 1 та 2.</summary>
internal sealed class FakeDirectory : IClinicDirectory
{
    public IReadOnlyList<Doctor> Doctors { get; } =
        [new Doctor("D-01", "Лікар Тестовий", "терапевт", 400m)];

    public Doctor? FindDoctor(string code) => Doctors.FirstOrDefault(d => d.Code == code);

    public Patient? FindPatient(int id) =>
        id is 1 or 2 ? new Patient(id, "Пацієнт", "p@example.com") : null;
}
