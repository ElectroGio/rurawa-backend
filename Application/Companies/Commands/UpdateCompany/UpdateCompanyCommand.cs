using Application.Abstractions.Messaging;
using Domain.ValueObjects;

namespace Application.Companies.Commands.UpdateCompany;

public sealed record UpdateCompanyCommand(
    Guid Id,
    string? Name,
    string? TaxId,
    string? BusinessCategory,
    string? BusinessSector,
    string? EmployeeSize,
    Address? Address,
    string? ReasonForUse,
    string? ProfileDescription,
    string? PersonType,
    List<string>? MainCrops): ICommand<Guid>;