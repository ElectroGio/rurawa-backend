using Domain.ValueObjects;

namespace Application.Companies.DTOs;

public sealed class CompanyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string TaxId { get; set; }
    public string BusinessCategory { get; set; }
    public string BusinessSector { get; set; }
    public string EmployeeSize { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string[] MainCrops { get; set; }
    public string PersonType { get; set; }
    public string ProfileDescription { get; set; }
    public string ReasonForUse { get; set; }
    
    public CompanyResponse(){}
}