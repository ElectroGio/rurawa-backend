using System.Net;
using System.Net.Mail;
using Application.Abstractions.Providers;
using Application.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Messaging.Email;

public class SmtpProvider : ISmtpProvider
{
    private readonly MailSettings _settings;

    public SmtpProvider(IOptions<MailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendMailAsync(MailMessage mail)
    {
        using var smtp = new SmtpClient(_settings.Host, _settings.Port);
        
        smtp.Credentials = new NetworkCredential(_settings.User, _settings.Password);
        smtp.EnableSsl = true;

        await smtp.SendMailAsync(mail);
    }
}