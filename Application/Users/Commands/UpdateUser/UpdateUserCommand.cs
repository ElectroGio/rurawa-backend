using Application.Abstractions.Messaging;
using Application.Common.DTOs;
using Domain.Entities;

namespace Application.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(
    Guid Id,
    string? FirstName,
    string? LastName,
    string? CountryCode,
    string? PhoneNumber,
    List<EmailDto>? Emails,
    List<Guid>? Roles,
    string? Profession,
    string? State,
    string? City,
    DateOnly? DateOfBirth,
    string? BloodType
) : ICommand<Guid>;