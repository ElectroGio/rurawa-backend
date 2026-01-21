using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Authentication.Commands.ResendVerificationCode;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.CommandHandlers;

public class ResendVerificationCodeCommandHandler : ICommandHandler<ResendVerificationCodeCommand, Unit>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ISmsVerificationService _smsVerificationService;

    public ResendVerificationCodeCommandHandler(
        UserManager<ApplicationUser> userManager,
        ISmsVerificationService smsVerificationService)
    {
        _userManager = userManager;
        _smsVerificationService = smsVerificationService;
    }

    public async Task<Unit> Handle(ResendVerificationCodeCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new Exception("User not found");
        }

        if (user.IsPhoneVerified)
        {
            throw new Exception("Phone number is already verified");
        }

        // Generate and send new verification code
        var verificationCode = await _smsVerificationService.SendVerificationCodeAsync(
            user.PhoneNumber!,
            cancellationToken
        );

        // Store verification code
        user.PhoneVerificationCode = verificationCode;
        user.PhoneVerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(user);

        return Unit.Value;
    }
}
