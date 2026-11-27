namespace ClinicReception.Legacy;

public sealed record AppointmentRequest(
    int AppointmentId,
    Patient Patient,
    List<VisitLine>? Items,
    AppointmentState State,
    string Currency,
    bool SendMail);
