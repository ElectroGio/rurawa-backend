using Domain.Entities.JsonModels;

namespace Application.Roles.DTOs;

public sealed record RoleResponse(
    Guid Id,
    string Name
)
{
}