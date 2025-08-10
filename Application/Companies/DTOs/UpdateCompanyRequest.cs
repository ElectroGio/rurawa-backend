using Domain.ValueObjects;

namespace Application.Companies.DTOs;

public sealed record UpdateCompanyRequest(
    string? Name,
    string? TaxId,
    string? BusinessCategory,
    string? BusinessSector,
    string? EmployeeSize,
    Address? Address,
    string? ReasonForUse,
    string? ProfileDescription,
    string? PersonType,
    List<string>? MainCrops);