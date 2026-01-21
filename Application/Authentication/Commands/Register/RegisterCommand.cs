using Application.Abstractions.Messaging;
using Application.Authentication.DTOs;

namespace Application.Authentication.Commands.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string DocumentNumber,
    string CountryCode,
    string PhoneNumber,
    Guid CompanyId
) : ICommand<AuthResponse>;
