using ClinicReception.Core.Abstractions;

namespace ClinicReception.Core.Notifications;

/// <summary>Пише сповіщення в заданий потік.</summary>
public sealed class TextWriterNotifier : INotifier
{
    private readonly TextWriter _output;

    /// <summary>Створює сповіщувач.</summary>
    /// <param name="output">Куди писати сповіщення.</param>
    public TextWriterNotifier(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    /// <inheritdoc />
    public void Notify(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        _output.WriteLine(message);
    }
}
