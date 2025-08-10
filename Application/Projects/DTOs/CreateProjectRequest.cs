namespace Application.Projects.DTOs;

public sealed record CreateProjectRequest(
    string Name,
    string Description,
    string Location,
    DateTime StartDate,
    DateTime EndDate,
    Guid ManagerId,
    string ImageUrl,
    string State
);