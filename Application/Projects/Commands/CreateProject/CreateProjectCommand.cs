using Application.Abstractions.Messaging;

namespace Application.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Name,
    string Description,
    string Location,
    DateTime StartDate,
    DateTime EndDate,
    Guid ManagerId,
    Guid CompanyId,
    string ImageUrl,
    string State) : ICommand<Guid>;