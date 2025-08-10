using Application.Abstractions.Providers;
using Application.Abstractions.Services;

namespace Infrastructure.Messaging.Sms;

public class SmsService : ISmsService
{
    private readonly ISmsProvider _smsProvider;
    
    public SmsService(ISmsProvider smsProvider)
    {
        _smsProvider = smsProvider;
    }

    public async Task SendSmsAsync(string to, string message)
    {
        await _smsProvider.SendSmsAsync(to, message);
    }
}