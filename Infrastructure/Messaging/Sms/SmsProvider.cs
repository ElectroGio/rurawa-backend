using Application.Abstractions.Providers;

namespace Infrastructure.Messaging.Sms;

public class SmsProvider : ISmsProvider
{
    public SmsProvider() {
    }

    public async Task SendSmsAsync(string to, string message)
    {
        using var httpClient = new HttpClient();
        
        var response = await httpClient.PostAsync("https://textbelt.com/text", new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("phone", to),
            new KeyValuePair<string, string>("message", message),
            new KeyValuePair<string, string>("key", "textbelt")
        }));

        response.EnsureSuccessStatusCode();
    }
}