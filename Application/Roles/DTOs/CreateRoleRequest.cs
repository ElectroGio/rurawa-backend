using Domain.Entities.JsonModels;

namespace Application.Roles.DTOs;

public sealed record CreateRoleRequest(
    string Name,
    Guid CompanyId,
    Permissions Permissions
)
{
}