using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Projects.Commands.CreateProject;

internal sealed class CreateProjectCommandHandler : ICommandHandler<CreateProjectCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProjectRepository _projectRepository;

    public CreateProjectCommandHandler(
        IUnitOfWork unitOfWork, IProjectRepository projectRepository
    )
    {
        _unitOfWork = unitOfWork;
        _projectRepository = projectRepository;
    }

    public async Task<Guid> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        // 1. Creates a new instance of the `Project` entity using the data from the command.
        var project = new Project(
            request.Name,
            request.Description,
            request.Location,
            request.StartDate, 
            request.EndDate,
            request.ManagerId,
            request.CompanyId,
            request.ImageUrl, 
            request.State);
        
        // 2. Adds the project to the repository using the provided abstraction.
        await _projectRepository.AddAsync(project);
        // 3. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return project.Id;
    }
}