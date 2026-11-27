namespace ClinicReception.Legacy;

public interface IDiscountRule
{
    bool Matches(PatientKind kind, int done);

    decimal Rate { get; }
}
