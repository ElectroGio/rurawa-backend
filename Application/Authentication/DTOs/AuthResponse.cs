namespace Application.Authentication.DTOs;

public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    Guid UserId,
    string Email,
    List<string> Roles,
    bool IsPhoneVerified,
    Guid? CompanyId
);
