namespace ClinicReception.Core.Legacy;

/// <summary>Архівний запис, який успадковує звичайний і забороняє зміни.</summary>
public class ArchivedAppointment : LegacyAppointment
{
    /// <summary>Створює архівний запис.</summary>
    /// <param name="id">Номер запису.</param>
    public ArchivedAppointment(int id) => Id = id;

    /// <inheritdoc />
    public override void AddLine(LegacyLine line) =>
        throw new NotSupportedException("Архів змінювати не можна");
}
