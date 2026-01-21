namespace Application.Authentication.DTOs;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string DocumentNumber,
    string CountryCode,
    string PhoneNumber,
    Guid CompanyId
);
