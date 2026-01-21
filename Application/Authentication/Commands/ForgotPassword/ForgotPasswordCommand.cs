using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Authentication.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(
    string Username
) : ICommand<Unit>;