using Application.Abstractions.Messaging;
using Application.Roles.DTOs;

namespace Application.Roles.Queries.GetRoles;

public sealed record GetRolesQuery(
    Guid? CompanyId
) : IQuery<List<RoleResponse>>;