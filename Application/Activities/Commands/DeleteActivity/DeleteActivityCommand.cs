using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Activities.Commands.DeleteActivity;

public sealed record DeleteActivityCommand(Guid Id) : ICommand<Unit>;