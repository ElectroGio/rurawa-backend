using Domain.Entities.Base;

namespace Domain.Entities;

public class Group : DomainObject
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public Guid CompanyId { get; private set; }
    public virtual Company Company { get; private set; }
    
    private readonly List<User> _users = new();
    public IReadOnlyCollection<User> Users => _users.AsReadOnly();

    private Group()
    {
    }

    public Group(string name, Guid companyId, string? description = null)
    {
        Name = name;
        CompanyId = companyId;
        Description = description;
    }

    public void UpdateName(string name)
    {
        Name = name;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void AddUser(User user)
    {
        if (!_users.Contains(user))
        {
            _users.Add(user);
        }
    }

    public void RemoveUser(User user)
    {
        _users.Remove(user);
    }
}
