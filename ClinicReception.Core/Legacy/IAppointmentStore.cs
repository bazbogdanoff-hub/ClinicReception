namespace ClinicReception.Core.Legacy;

/// <summary>Старий широкий інтерфейс сховища.</summary>
public interface IAppointmentStore
{
    /// <summary>Додає запис.</summary>
    /// <param name="appointment">Запис.</param>
    void Add(LegacyAppointment appointment);

    /// <summary>Повертає запис за номером.</summary>
    /// <param name="id">Номер запису.</param>
    /// <returns>Запис.</returns>
    LegacyAppointment GetById(int id);

    /// <summary>Зберігає запис у файл.</summary>
    /// <param name="appointment">Запис.</param>
    /// <param name="path">Шлях до файлу.</param>
    void SaveToFile(LegacyAppointment appointment, string path);

    /// <summary>Надсилає лист.</summary>
    /// <param name="recipient">Адреса.</param>
    /// <param name="body">Текст листа.</param>
    void SendEmail(string recipient, string body);

    /// <summary>Вивантажує записи в CSV.</summary>
    /// <returns>Текст CSV.</returns>
    string ExportCsv();

    /// <summary>Робить резервну копію.</summary>
    /// <param name="folder">Тека для копії.</param>
    void Backup(string folder);

    /// <summary>Друкує рахунок.</summary>
    /// <param name="appointment">Запис.</param>
    void PrintInvoice(LegacyAppointment appointment);
}
