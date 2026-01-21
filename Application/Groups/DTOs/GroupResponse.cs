namespace Application.Groups.DTOs;

public sealed record GroupResponse(
    Guid Id,
    string Name,
    string? Description,
    Guid CompanyId,
    int UserCount,
    DateTime CreatedAt
);
