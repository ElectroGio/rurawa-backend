namespace Application.Activities.DTOs;

public sealed record UpdateActivityRequest(
    string? Name,
    string? Description,
    string? Type,
    DateTime? StartDate,
    DateTime? EndDate);