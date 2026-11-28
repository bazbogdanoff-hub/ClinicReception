namespace ClinicReception.Core.Application;

/// <summary>Дані клініки, з якими працюють сценарії.</summary>
/// <param name="Appointments">Сховище записів.</param>
/// <param name="Directory">Довідники.</param>
public sealed record ClinicData(IAppointmentRepository Appointments, IClinicDirectory Directory);
