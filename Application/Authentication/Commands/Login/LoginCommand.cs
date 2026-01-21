using Application.Abstractions.Messaging;
using Application.Authentication.DTOs;

namespace Application.Authentication.Commands.Login;

public sealed record LoginCommand(
    string Email,
    string Password
) : ICommand<AuthResponse>;
