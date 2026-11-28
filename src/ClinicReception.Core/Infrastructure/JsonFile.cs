using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicReception.Core.Infrastructure;

/// <summary>Читання і запис JSON-файлів.</summary>
internal static class JsonFile
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>Читає значення з файлу.</summary>
    /// <typeparam name="T">Тип значення.</typeparam>
    public static T Read<T>(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), _options)
                ?? throw new InvalidDataException($"Файл {path} порожній.");
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new InvalidDataException($"Файл {path} пошкоджено.", ex);
        }
    }

    /// <summary>Пише значення у файл.</summary>
    /// <typeparam name="T">Тип значення.</typeparam>
    // Спершу тимчасовий файл, щоб збій не зіпсував старі дані.
    public static void Write<T>(string path, T value)
    {
        string temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(value, _options));
        File.Move(temporary, path, overwrite: true);
    }
}
