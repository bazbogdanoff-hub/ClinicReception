using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Application;

/// <summary>Спільні запити до сховища.</summary>
public static class AppointmentRepositoryExtensions
{
    /// <summary>Записи одного лікаря.</summary>
    /// <param name="repository">Сховище.</param>
    /// <param name="doctorCode">Код лікаря.</param>
    /// <returns>Записи в будь-якому стані.</returns>
    public static IReadOnlyList<Appointment> OfDoctor(
        this IAppointmentRepository repository,
        string doctorCode)
    {
        ArgumentNullException.ThrowIfNull(repository);
        return repository.GetAll().Where(a => a.DoctorCode == doctorCode).ToList();
    }
}
