namespace Application.Abstractions.Services;

public interface ISmsVerificationService
{
    Task<string> SendVerificationCodeAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<bool> ValidateVerificationCodeAsync(Guid userId, string code, CancellationToken cancellationToken = default);
}
