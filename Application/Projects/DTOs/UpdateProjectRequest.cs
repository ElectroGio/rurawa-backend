namespace Application.Projects.DTOs;

public sealed record UpdateProjectRequest(
    string? Name,
    string? Description,
    string? Location,
    DateTime? StartDate,
    DateTime? EndDate,
    Guid? ManagerId,
    string? ImageUrl,
    string? State
    );