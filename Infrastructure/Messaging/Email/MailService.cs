using System.Net.Mail;
using Application.Abstractions.Providers;
using Application.Abstractions.Services;

namespace Infrastructure.Messaging.Email;

public class MailService : IMailService
{
    private readonly ISmtpProvider _smtpProvider;
    
    public MailService(ISmtpProvider smtpProvider)
    {
        _smtpProvider = smtpProvider;
    }

    public async Task SendMailAsync(string from, string to, string subject, string body)
    {
        var mail = new MailMessage
        {
            From = new MailAddress(from),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        mail.To.Add(to);
        
        await _smtpProvider.SendMailAsync(mail);
    }
}