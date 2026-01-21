using Application.Abstractions.Messaging;
using Application.Abstractions.Services;

namespace Application.Authentication.Commands.VerifyPhone;

public class VerifyPhoneCommandHandler : ICommandHandler<VerifyPhoneCommand, bool>
{
    private readonly ISmsVerificationService _smsVerificationService;

    public VerifyPhoneCommandHandler(ISmsVerificationService smsVerificationService)
    {
        _smsVerificationService = smsVerificationService;
    }

    public async Task<bool> Handle(VerifyPhoneCommand request, CancellationToken cancellationToken)
    {
        var isValid = await _smsVerificationService.ValidateVerificationCodeAsync(
            request.UserId,
            request.Code,
            cancellationToken
        );

        if (!isValid)
        {
            throw new Exception("Invalid or expired verification code");
        }

        return true;
    }
}
