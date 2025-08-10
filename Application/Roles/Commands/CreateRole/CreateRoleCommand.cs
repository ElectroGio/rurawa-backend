using Application.Abstractions.Messaging;
using Domain.Entities.JsonModels;

namespace Application.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand(
    string Name,
    Guid CompanyId,
    Permissions Permissions
) : ICommand<Guid>;