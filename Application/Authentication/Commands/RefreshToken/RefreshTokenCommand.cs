using Application.Abstractions.Messaging;
using Application.Authentication.DTOs;

namespace Application.Authentication.Commands.RefreshToken;

public sealed record RefreshTokenCommand(
    string RefreshToken
) : ICommand<TokenResponse>;
