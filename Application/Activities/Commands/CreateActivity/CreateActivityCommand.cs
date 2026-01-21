using Application.Abstractions.Messaging;

namespace Application.Activities.Commands.CreateActivity;

public record CreateActivityCommand(
    string Name,
    string Description,
    string Type,
    DateTime StartDate,
    DateTime EndDate,
    Guid ProjectId
) : ICommand<Guid>;