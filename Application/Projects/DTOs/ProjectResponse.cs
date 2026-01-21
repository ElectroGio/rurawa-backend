namespace Application.Projects.DTOs;

public sealed record ProjectResponse(
    Guid Id,
    string Name,
    string Description,
    string Location,
    DateTime StartDate,
    DateTime EndDate,
    Guid ManagerId,
    Guid CompanyId,
    string ImageUrl,
    string State
)
{
}