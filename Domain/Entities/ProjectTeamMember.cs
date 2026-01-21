using Domain.Entities.Base;

namespace Domain.Entities;

public class ProjectTeamMember : DomainObject
{
    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public string Role { get; private set; } // Director, Coordinador, Supervisor, Analista, Tecnico

    // Navigation properties
    public virtual Project? Project { get; private set; }
    public virtual User? User { get; private set; }

    public ProjectTeamMember()
    {
    }

    public ProjectTeamMember(Guid projectId, Guid userId, string role)
    {
        ProjectId = projectId;
        UserId = userId;
        Role = role;
    }

    public void UpdateRole(string role)
    {
        Role = role;
    }
}
