namespace ClinicReception.App;

/// <summary>Збереження CSV-звіту у файл.</summary>
public static class CsvExport
{
    /// <summary>Записує готовий текст CSV у файл.</summary>
    /// <param name="path">Шлях до файлу.</param>
    /// <param name="csv">Вміст звіту.</param>
    public static void Save(string path, string csv)
    {
        var writer = new StreamWriter(path);
        writer.Write(csv);
        writer.Close();
    }
}
