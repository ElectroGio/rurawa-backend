using Application.Abstractions.Messaging;
using Application.Abstractions.Services;

namespace Application.Authentication.Commands.ConfirmForgotPassword;

internal sealed class ConfirmForgotPasswordCommandHandler : ICommandHandler<ConfirmForgotPasswordCommand, bool>
{
    private readonly ICognitoService _cognitoService;

    public ConfirmForgotPasswordCommandHandler(ICognitoService cognitoService)
    {
        _cognitoService = cognitoService;
    }

    public async Task<bool> Handle(ConfirmForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        return await _cognitoService.ConfirmForgotPasswordAsync(
            request.Username,
            request.Password,
            request.ConfirmationCode
        );
    }
}