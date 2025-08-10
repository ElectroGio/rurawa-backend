namespace Application.Authentication.DTOs;

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken
);