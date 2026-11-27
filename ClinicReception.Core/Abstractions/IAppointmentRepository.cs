using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Abstractions;

/// <summary>Сховище записів на прийом: лише зберігання, без розрахунків.</summary>
public interface IAppointmentRepository
{
    /// <summary>Додає новий запис.</summary>
    /// <param name="appointment">Запис на прийом.</param>
    void Add(Appointment appointment);

    /// <summary>Повертає запис за номером.</summary>
    /// <param name="id">Номер запису.</param>
    /// <returns>Знайдений запис або null, якщо такого номера немає.</returns>
    Appointment? GetById(int id);

    /// <summary>Повертає всі записи.</summary>
    /// <returns>Копія списку записів.</returns>
    IReadOnlyList<Appointment> GetAll();
}
