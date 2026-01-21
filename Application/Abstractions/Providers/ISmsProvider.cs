namespace Application.Abstractions.Providers;

public interface ISmsProvider
{
    Task SendSmsAsync(string to, string message, CancellationToken cancellationToken = default);
}
