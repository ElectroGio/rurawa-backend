using Application.Abstractions.Messaging;

namespace Application.Authentication.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(
    string Username
) : ICommand<bool>;