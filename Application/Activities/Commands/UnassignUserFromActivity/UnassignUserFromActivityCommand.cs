using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Activities.Commands.UnassignUserFromActivity;

public sealed record UnassignUserFromActivityCommand(
    Guid ActivityId,
    Guid UserId
) : ICommand<Unit>;
