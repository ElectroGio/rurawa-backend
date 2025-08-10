using Domain.Entities.Base;
using Domain.Entities.JsonModels;

namespace Domain.Entities;

public class Role : DomainObject
{
    public string Name { get; private set; }
    public Permissions Permissions { get; private set; }
    public Guid CompanyId { get; private set; }
    public virtual Company Company { get; private set; }
    public ICollection<User> Users { get; private set; }

    private Role()
    {
        Users = new List<User>();
    }

    public Role(string name, Guid companyId, Permissions permissions)
    {
        Name = name;
        CompanyId = companyId;
        Permissions = permissions;
        Users = new List<User>();
    }
}