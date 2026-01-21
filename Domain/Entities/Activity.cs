using Domain.Entities.Base;

namespace Domain.Entities;

public enum ActivityType
{
    Survey,
    Training
}

public class Activity:DomainObject
{
    public string Name { get; private set; }
    public string Description  {get; private set; }
    // Types in Figma: Capacitación y Encuesta
    public string Type { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public Guid ProjectId { get; private set; }
    public virtual Project? Project { get; private set; }
    
    private readonly List<User> _assignedUsers = new();
    public IReadOnlyCollection<User> AssignedUsers => _assignedUsers.AsReadOnly();
    
    // TODO: consultar sobre cómo se maneja este apartado del Figma.
    // public Object AdjuntarActividad  { get; private set; }
    // public Object WorkZone  { get; private set; }

    public Activity()
    {
    }

    public Activity(string name, string description, string type, DateTime startDate, DateTime endDate, Guid projectId)
    {
        Name = name;
        Description = description;
        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        ProjectId = projectId;
    }
    public void UpdateName(string newName)
    {
        Name = newName;
    }

  
    public void UpdateDescription(string newDescription)
    {
        Description = newDescription;
    }
    
    public void UpdateType(string newType)
    {
        Type = newType;
    }
    
    public void UpdateStartDate(DateTime newStartDate)
    {
        if (newStartDate > EndDate)
        {
            throw new ArgumentException("The start date cannot be later than the end date.", nameof(newStartDate));
        }

        StartDate = newStartDate;
    }
    
    public void UpdateEndDate(DateTime newEndDate)
    {
        if (newEndDate < StartDate)
        {
            throw new ArgumentException("The end date cannot be earlier than the start date.", nameof(newEndDate));
        }

        EndDate = newEndDate;
    }
    
    public void AssignUser(User user)
    {
        if (!_assignedUsers.Contains(user))
        {
            _assignedUsers.Add(user);
        }
    }

    public void UnassignUser(User user)
    {
        _assignedUsers.Remove(user);
    }
}
