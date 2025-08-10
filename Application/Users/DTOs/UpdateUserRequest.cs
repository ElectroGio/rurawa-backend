using System.Text.Json.Serialization;
using Application.Common.DTOs;
using Domain.Entities;

namespace Application.Users.DTOs;

// public sealed record UpdateUserRequest(
//     string? FirstName,
//     string? LastName,
//     string? CountryCode,
//     string? PhoneNumber,
//     List<EmailDto>? Emails,
//     List<Guid>? Roles,
//     string? State,
//     string? City,
//     DateTime? DateOfBirth,
//     BloodType? BloodType
// ){};

public sealed record UpdateUserRequest(
    string? FirstName,
    string? LastName,
    string? CountryCode,
    string? PhoneNumber,
    List<EmailDto>? Emails,
    List<Guid>? Roles,
    string? State,
    string? City,
    DateOnly? DateOfBirth,
    string? BloodType
);