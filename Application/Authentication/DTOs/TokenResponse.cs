namespace Application.Authentication.DTOs;

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken,
    string UserId,
    string Email,
    string[] Roles,
    string? CompanyId
);