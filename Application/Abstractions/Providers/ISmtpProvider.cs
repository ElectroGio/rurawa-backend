using System.Net.Mail;

namespace Application.Abstractions.Providers;

public interface ISmtpProvider
{
    Task SendMailAsync(MailMessage mail);
}