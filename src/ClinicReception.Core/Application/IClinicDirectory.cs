using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Application;

/// <summary>Довідники лікарів і пацієнтів.</summary>
public interface IClinicDirectory
{
    /// <summary>Усі лікарі.</summary>
    IReadOnlyList<Doctor> Doctors { get; }

    /// <summary>Шукає лікаря за кодом.</summary>
    /// <param name="code">Код.</param>
    /// <returns>Лікар або null.</returns>
    Doctor? FindDoctor(string code);

    /// <summary>Шукає пацієнта за номером.</summary>
    /// <param name="id">Номер.</param>
    /// <returns>Пацієнт або null.</returns>
    Patient? FindPatient(int id);
}
