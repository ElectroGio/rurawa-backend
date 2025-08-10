using Domain.Entities.Base;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Company : DomainObject
{
    public string Name { get; private set; }
    public string TaxId { get; private set; }
    public string BusinessCategory { get; private set; }
    public string BusinessSector { get; private set; }
    public string EmployeeSize { get; private set; }
    public Address Address { get; private set; }

    public string ReasonForUse { get; private set; }
    public string ProfileDescription { get; private set; }
    public string PersonType { get; private set; }
    public IList<string> MainCrops { get; private set; }

    public ICollection<User> Users { get; private set; }
    public ICollection<Role> Roles { get; private set; }
    
    private Company()
    {
        MainCrops = new List<string>();
        Users = new List<User>();
        Roles = new List<Role>();
    }
    
    

    public Company(string name, string taxId, string businessCategory, string businessSector, string employeeSize,
        Address address, string reasonForUse, string profileDescription, string personType, List<string> mainCrops)
    {
        Name = name;
        TaxId = taxId;
        EmployeeSize = employeeSize;
        Address = address;
        BusinessCategory = businessCategory;
        BusinessSector = businessSector;
        ReasonForUse = reasonForUse;
        ProfileDescription = profileDescription;
        PersonType = personType;
        MainCrops = mainCrops;
        Users = new List<User>();
        Roles = new List<Role>();
    }
    
    public void UpdateName(string name)
        {
            Name = name;
        }
    
        public void UpdateTaxId(string taxId)
        {
            TaxId = taxId;
        }
        
        public void UpdateBusinessCategory(string businessCategory)
        {
            BusinessCategory = businessCategory;
        }
        
        public void UpdateBusinessSector(string businessSector)
        {
            BusinessSector = businessSector;
        }
        
        public void UpdateEmployeeSize(string employeeSize)
        {
            EmployeeSize = employeeSize;
        }
        
        public void UpdateAddress(Address address)
        {
            Address = address;
        }
        
        public void UpdateReasonForUse(string reasonForUse)
        {
            ReasonForUse = reasonForUse;
        }

        public void UpdateProfileDescription(string profileDescription)
        {
            ProfileDescription = profileDescription;
        }
        
        public void UpdatePersonType(string personType)
        {
            PersonType = personType;
        }

        public void UpdateMainCrops(List<string> mainCrops)
        {
            // You can choose to replace the entire list or modify it accordingly.
            MainCrops = mainCrops;
        }
    
}