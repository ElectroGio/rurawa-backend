using Application.Abstractions.Messaging;
using Application.Common.DTOs;

namespace Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    string FirstName,
    string LastName,
    string DocumentNumber,
    List<EmailDto> Emails,
    string CountryCode,
    string PhoneNumber,
    Guid CompanyId,
    List<Guid> Roles,
    string Password
) : ICommand<Guid>;