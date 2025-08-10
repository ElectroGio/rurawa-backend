using System.Text.Json.Serialization;

namespace Domain.Entities.JsonModels;

public class Permissions
{
    [JsonPropertyName("canAccessAdminPanel")]
    public bool CanAccessAdminPanel { get; private set; }

    [JsonPropertyName("canManageUsers")]
    public bool CanManageUsers { get; private set; }

    public Permissions()
    {
    }

    public Permissions(bool canAccessAdminPanel, bool canManageUsers)
    {
        CanAccessAdminPanel = canAccessAdminPanel;
        CanManageUsers = canManageUsers;
    }

    public static Permissions FullAccess()
    {
        return new Permissions
        {
            CanAccessAdminPanel = true,
            CanManageUsers = true
        };
    }
}