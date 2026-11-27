using ClinicReception.App;

namespace ClinicReception.Tests;

/// <summary>Запис у журнал аудиту та звільнення файлу.</summary>
public class FileAuditLogTests
{
    /// <summary>Рядки дописуються, після Dispose файл вільний, а Write кидає виняток.</summary>
    [Fact]
    public void Write_ThenDispose_AppendsLinesAndReleasesFile()
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.log");
        try
        {
            using (var first = new FileAuditLog(path))
            {
                first.Write("place", 1);
            }

            var second = new FileAuditLog(path);
            second.Write("add-item", 1);
            second.Dispose();
            second.Dispose();

            Assert.Throws<ObjectDisposedException>(() => second.Write("place", 2));
            string[] lines = File.ReadAllLines(path);
            Assert.Equal(2, lines.Length);
            Assert.EndsWith(";add-item;1", lines[1], StringComparison.Ordinal);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
