namespace ClinicReception.Core.Legacy;

/// <summary>Заглушка поштового клієнта: листи нікуди не надсилаються.</summary>
public class SmtpMailer
{
    /// <summary>Надсилає лист.</summary>
    /// <param name="to">Адреса.</param>
    /// <param name="subject">Тема.</param>
    /// <param name="body">Текст листа.</param>
    public void Send(string to, string subject, string body)
    {
    }
}
