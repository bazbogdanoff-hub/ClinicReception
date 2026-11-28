namespace ClinicReception.Tests;

/// <summary>Стежить за довжиною рядків і файлів: аналізатори цього не вміють.</summary>
public class SourceRulesTests
{
    private const int MaxLineLength = 100;

    private const int MaxFileLines = 500;

    /// <summary>Жоден рядок коду не довший за 100 символів (F-02).</summary>
    [Fact]
    public void Sources_Lines_AreNotTooLong()
    {
        var tooLong = SourceFiles()
            .SelectMany(file => File.ReadAllLines(file)
                .Select((line, index) => (line.Length, At: $"{file}:{index + 1}")))
            .Where(line => line.Length > MaxLineLength)
            .Select(line => line.At);

        Assert.Empty(tooLong);
    }

    /// <summary>Файлів довших за 500 рядків немає.</summary>
    [Fact]
    public void Sources_Files_AreNotTooBig()
    {
        var tooBig = SourceFiles().Where(file => File.ReadAllLines(file).Length > MaxFileLines);

        Assert.Empty(tooBig);
    }

    private static IEnumerable<string> SourceFiles()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder.GetFiles("ClinicReception.sln").Length == 0)
        {
            folder = folder.Parent
                ?? throw new InvalidOperationException("Не знайдено теку з рішенням.");
        }

        char slash = Path.DirectorySeparatorChar;
        return Directory
            .EnumerateFiles(folder.FullName, "*.cs", SearchOption.AllDirectories)
            .Where(file => !file.Contains($"{slash}obj{slash}", StringComparison.Ordinal));
    }
}
