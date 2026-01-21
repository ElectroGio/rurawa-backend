using System.ComponentModel.DataAnnotations;
using Domain.Entities.Base;

namespace Domain.Entities;

public class Project:DomainObject
{
    public string Name { get; set; }
    public string Description  {get; private set; }
    public string Location { get; private set; }
    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; private set; }
    [Required]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; private set; }
    public Guid ManagerId {get; private set;}
    public Guid CompanyId {get; private set;}
    public string ImageUrl {get; private set;}
    public string State {get; private set;}

    public Project()
    {
    }

    public Project(string name, string description, string location, DateTime startDate, DateTime endDate, Guid managerId, Guid companyId, string imageUrl, string state)
    {
        Name = name;
        Description = description;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;
        ManagerId = managerId;
        CompanyId = companyId;
        ImageUrl = imageUrl;
        State = state;
    }
    
    public void UpdateName(string name)
    {
        Name = name;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }

    public void UpdateLocation(string location)
    {
        Location = location;
    }

    public void UpdateStartDate(DateTime startDate)
    {
        if (startDate > EndDate)
        {
            throw new ArgumentException("Start date cannot be later than the end date.");
        }
        StartDate = startDate;
    }

    public void UpdateEndDate(DateTime endDate)
    {
        if (endDate < StartDate)
        {
            throw new ArgumentException("End date cannot be earlier than the start date.");
        }
        EndDate = endDate;
    }

    public void UpdateManagerId(Guid managerId)
    {
        ManagerId = managerId;
    }

    public void UpdateImageUrl(string imageUrl)
    {
        ImageUrl = imageUrl;
    }

    public void UpdateState(string state)
    {
        State = state;
    }

    // encargados
    // public List<User> AssignedUsers;

    // Actividades
    // public List<Activity> Activities;
    
    // Fincas
    // public List<Object> Properties;

}