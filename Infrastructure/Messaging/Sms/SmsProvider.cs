using Application.Abstractions.Providers;
using Application.Settings;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Infrastructure.Messaging.Sms;

public class SmsProvider : ISmsProvider
{
    private readonly SmsSettings _smsSettings;

    public SmsProvider(IOptions<SmsSettings> smsSettings)
    {
        _smsSettings = smsSettings.Value;
        TwilioClient.Init(_smsSettings.AccountSid, _smsSettings.AuthToken);
    }

    public async Task SendSmsAsync(string to, string message, CancellationToken cancellationToken = default)
    {
        var messageOptions = new CreateMessageOptions(new PhoneNumber(to))
        {
            From = new PhoneNumber(_smsSettings.PhoneNumber),
            Body = message
        };

        await MessageResource.CreateAsync(messageOptions);
    }
}