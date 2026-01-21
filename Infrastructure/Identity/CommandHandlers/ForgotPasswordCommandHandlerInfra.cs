using Application.Abstractions.Messaging;
using Application.Authentication.Commands.ForgotPassword;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.CommandHandlers;

public class ForgotPasswordCommandHandler : ICommandHandler<ForgotPasswordCommand, Unit>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ForgotPasswordCommandHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Unit> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Username);
        
        // Don't reveal if user exists or not for security
        if (user == null)
        {
            return Unit.Value;
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        
        // TODO: Send email with reset token
        // await _emailService.SendPasswordResetEmailAsync(user.Email, resetToken);

        return Unit.Value;
    }
}
