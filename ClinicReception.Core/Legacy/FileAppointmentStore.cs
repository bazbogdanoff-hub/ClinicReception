using System.Text.Json;

namespace ClinicReception.Core.Legacy;

/// <summary>Старе збереження запису у JSON-файл.</summary>
public class FileAppointmentStore
{
    /// <summary>Записує запис у файл.</summary>
    /// <param name="appointment">Запис.</param>
    /// <param name="path">Шлях до файлу.</param>
    public void SaveToFile(LegacyAppointment appointment, string path) =>
        File.WriteAllText(path, JsonSerializer.Serialize(appointment));
}
