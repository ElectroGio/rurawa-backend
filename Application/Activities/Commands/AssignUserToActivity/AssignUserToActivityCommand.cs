using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Activities.Commands.AssignUserToActivity;

public sealed record AssignUserToActivityCommand(
    Guid ActivityId,
    Guid UserId
) : ICommand<Unit>;
