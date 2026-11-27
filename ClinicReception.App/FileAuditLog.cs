namespace ClinicReception.App;

/// <summary>Журнал аудиту у файлі: дописує по одному рядку на операцію.</summary>
public sealed class FileAuditLog : IDisposable
{
    private readonly StreamWriter _writer;

    private bool _disposed;

    /// <summary>Відкриває файл журналу на дописування.</summary>
    /// <param name="path">Шлях до файлу.</param>
    public FileAuditLog(string path) => _writer = new StreamWriter(path, append: true);

    /// <summary>Дописує рядок «час;операція;номер документа».</summary>
    /// <param name="operation">Назва операції.</param>
    /// <param name="documentId">Номер документа.</param>
    public void Write(string operation, int documentId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _writer.WriteLine($"{DateTimeOffset.Now:O};{operation};{documentId}");

        // Скидаємо одразу, щоб збій диска проявився тут, а не під час закриття.
        _writer.Flush();
    }

    /// <summary>Закриває файл. Повторний виклик нічого не робить.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _writer.Dispose();
    }
}
