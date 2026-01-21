using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Groups.Commands.UpdateGroup;

public sealed record UpdateGroupCommand(
    Guid GroupId,
    string? Name,
    string? Description
) : ICommand<Unit>;
