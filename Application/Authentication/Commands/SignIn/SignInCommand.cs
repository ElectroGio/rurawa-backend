using Application.Abstractions.Messaging;
using Application.Authentication.DTOs;

namespace Application.Authentication.Commands.SignIn;

public sealed record SignInCommand(
    string Username,
    string Password
) : ICommand<TokenResponse>;