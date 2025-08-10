using Application.Abstractions.Messaging;

namespace Application.Authentication.Commands.ConfirmForgotPassword;

public sealed record ConfirmForgotPasswordCommand(
    string Username,
    string Password,
    string ConfirmationCode
) : ICommand<bool>;