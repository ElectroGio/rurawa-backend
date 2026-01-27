using Domain.Entities;

namespace Application.Users.DTOs;

public sealed class UserResponse
{
    // Use "init" to ensure that the data does not change after initialization.
    public Guid Id { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public Guid CompanyId { get; init; }
    public string PhoneNumber { get; init; }
    public string CountryCode { get; init; }
    public string? BloodType { get; init; }
    public string? City { get; init; }
    public DateOnly? DateOfBirth { get; init; }
    public string? Profession { get; init; }
    public string? State { get; init; }
    
    public UserResponse() { }
}