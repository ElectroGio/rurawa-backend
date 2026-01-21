using Application.Abstractions.Messaging;

namespace Application.Authentication.Commands.VerifyPhone;

public sealed record VerifyPhoneCommand(
    Guid UserId,
    string Code
) : ICommand<bool>;
