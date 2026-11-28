using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Application;

/// <summary>Сховище записів.</summary>
public interface IAppointmentRepository
{
    /// <summary>Додає новий запис.</summary>
    /// <param name="appointment">Запис.</param>
    void Add(Appointment appointment);

    /// <summary>Шукає запис за номером.</summary>
    /// <param name="id">Номер.</param>
    /// <returns>Запис або null.</returns>
    Appointment? GetById(int id);

    /// <summary>Усі записи.</summary>
    /// <returns>Копія списку.</returns>
    IReadOnlyList<Appointment> GetAll();

    /// <summary>Зберігає зміни.</summary>
    void Save();
}
