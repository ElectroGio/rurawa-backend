namespace Application.Users.DTOs;

public sealed record UserRequest(
    string FirstName,
    string LastName,
    string DocumentNumber,
    string Email,
    string CountryCode,
    string PhoneNumber,
    string Password
);