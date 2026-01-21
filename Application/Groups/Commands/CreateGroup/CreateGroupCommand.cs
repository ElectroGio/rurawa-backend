using Application.Abstractions.Messaging;

namespace Application.Groups.Commands.CreateGroup;

public sealed record CreateGroupCommand(
    string Name,
    string? Description,
    Guid CompanyId
) : ICommand<Guid>;
