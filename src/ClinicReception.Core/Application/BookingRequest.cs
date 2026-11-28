namespace ClinicReception.Core.Application;

/// <summary>Запит на запис (UC-01).</summary>
/// <param name="PatientId">Номер пацієнта.</param>
/// <param name="DoctorCode">Код лікаря.</param>
/// <param name="Start">Бажаний початок.</param>
public sealed record BookingRequest(int PatientId, string DoctorCode, DateTimeOffset Start);
