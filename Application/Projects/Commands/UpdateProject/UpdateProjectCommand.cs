using Application.Abstractions.Messaging;

namespace Application.Projects.Commands.UpdateProject;

public sealed record UpdateProjectCommand(
    Guid Id,
    string? Name,
    string? Description,
    string? Location,
    DateTime? StartDate,
    DateTime? EndDate,
    Guid? ManagerId,
    string? ImageUrl,
    string? State
    ): ICommand<Guid>;