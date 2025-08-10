using Application.Common.DTOs;
using Domain.Entities;

namespace Application.Users.DTOs;

public sealed record CreateUserRequest(
    string FirstName,
    string LastName,
    string DocumentNumber,
    List<EmailDto> Emails,
    string CountryCode,
    string PhoneNumber,
    Guid CompanyId,
    List<Guid> Roles,
    string Password
);