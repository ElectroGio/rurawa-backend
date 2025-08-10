using Application.Common.DTOs;

namespace Application.Companies.DTOs;

public sealed record CompanyRequest(
    string Name,
    string TaxId,
    string BusinessCategory,
    string BusinessSector,
    string EmployeeSize,
    AddressDto Address,
    string ReasonForUse,
    string ProfileDescription,
    string PersonType,
    List<string> MainCrops
);