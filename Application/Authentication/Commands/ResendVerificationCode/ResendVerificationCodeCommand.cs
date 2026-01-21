using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Authentication.Commands.ResendVerificationCode;

public sealed record ResendVerificationCodeCommand(
    Guid UserId
) : ICommand<Unit>;
