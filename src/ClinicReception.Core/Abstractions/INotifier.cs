namespace ClinicReception.Core.Abstractions;

/// <summary>Надсилання сповіщень, окремо від зберігання.</summary>
public interface INotifier
{
    /// <summary>Надсилає сповіщення.</summary>
    /// <param name="message">Текст сповіщення.</param>
    void Notify(string message);
}
