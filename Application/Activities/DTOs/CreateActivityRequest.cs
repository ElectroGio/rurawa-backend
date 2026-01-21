namespace Application.Activities.DTOs;

public sealed record CreateActivityRequest(
    string Name,
    string Description,
    string Type,
    DateTime StartDate,
    DateTime EndDate,
    Guid ProjectId
    // TODO: Add the other common fields between "surveys" and "trainings".
);