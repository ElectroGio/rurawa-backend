using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(Guid Id) : ICommand<Unit>;