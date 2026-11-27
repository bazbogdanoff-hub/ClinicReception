using System.Reflection;

namespace ClinicReception.Core;

/// <summary>Каже, яка зараз версія програми.</summary>
public static class VersionInfo
{
    /// <summary>Версія з Directory.Build.props без службового хвоста.</summary>
    /// <returns>Рядок на кшталт 0.8.0.</returns>
    public static string Current()
    {
        var assembly = typeof(VersionInfo).Assembly;
        var attribute = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
        var raw = attribute?.InformationalVersion ?? "0.0.0";
        var plus = raw.IndexOf('+', StringComparison.Ordinal);
        return plus < 0 ? raw : raw[..plus];
    }

    /// <summary>Навмисна помилка, щоб побачити червоний конвеєр.</summary>
    /// <returns>Підпис.</returns>
    public static string Describe()
    {
        string note;
        return "Версія";
    }
}
