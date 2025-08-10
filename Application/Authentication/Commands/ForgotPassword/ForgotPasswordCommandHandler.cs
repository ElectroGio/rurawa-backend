using Application.Abstractions.Messaging;
using Application.Abstractions.Services;

namespace Application.Authentication.Commands.ForgotPassword;

internal sealed class ForgotPasswordCommandHandler : ICommandHandler<ForgotPasswordCommand, bool>
{
    private readonly ICognitoService _cognitoService;

    public ForgotPasswordCommandHandler(ICognitoService cognitoService)
    {
        _cognitoService = cognitoService;
    }

    public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        return await _cognitoService.ForgotPasswordAsync(request.Username);
    }
}