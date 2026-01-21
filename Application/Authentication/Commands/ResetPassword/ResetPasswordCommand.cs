using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Authentication.Commands.ResetPassword;

public sealed record ResetPasswordCommand(
    string Email,
    string Token,
    string NewPassword
) : ICommand<Unit>;
