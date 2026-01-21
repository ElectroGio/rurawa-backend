namespace Application.Activities.DTOs;

public sealed record ActivityResponse(
    Guid Id,
    string Name,
    string Description,
    string Type,
    DateTime StartDate,
    DateTime EndDate,
    Guid ProjectId
    );