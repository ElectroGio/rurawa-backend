using Application.Abstractions.Messaging;

namespace Application.Activities.Commands.UpdateActivity;

public sealed record UpdateActivityCommand(
    Guid Id,
    string? Name,
    string? Description,
    string? Type,
    DateTime? StartDate,
    DateTime? EndDate
): ICommand<Guid>;