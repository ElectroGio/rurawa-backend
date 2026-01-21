namespace Application.Groups.DTOs;

public sealed record GroupRequest(
    string Name,
    string? Description,
    Guid CompanyId
);
