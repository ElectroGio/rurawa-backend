namespace Application.Authentication.DTOs;

public sealed record VerifyPhoneRequest(
    Guid UserId,
    string Code
);
