using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Exceptions;

namespace Application.Projects.Commands.UpdateProject;

internal sealed class UpdateProjectCommandHandler : ICommandHandler<UpdateProjectCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;

    public UpdateProjectCommandHandler(
        IUnitOfWork unitOfWork, IUserRepository userRepository, IProjectRepository projectRepository
    )
    {
        _unitOfWork = unitOfWork;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
    }


    public async Task<Guid> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        // 1. Try to find a project with the id sent.
        var project = await _projectRepository.GetByIdAsync(request.Id);

        if (project is null) throw new ProjectNotFoundException(request.Id);

        // 2. Update each property sent into request.
        if (request.Name is not null)
            project.Name = request.Name;


        if (request.Description is not null)
        {
            project.UpdateDescription(request.Description);
        }

        if (request.Location is not null)
        {
            project.UpdateLocation(request.Location);
        }

        if (request.StartDate.HasValue)
            project.UpdateStartDate(request.StartDate.Value);

        if (request.EndDate is not null)
            project.UpdateEndDate(request.EndDate.Value);

        if(request.ImageUrl is not null)
            project.UpdateImageUrl(request.ImageUrl);
        
        if(request.State is not null)
            project.UpdateState(request.State);

        // 3. If its necessary update the Project Id, search it using the repository.
        if (request.ManagerId.HasValue)
        {
            var managerIdToUpdate = await _userRepository.GetByIdAsync(request.ManagerId.Value);

            if (managerIdToUpdate is null) throw new UserNotFoundException(request.ManagerId.Value);
            project.UpdateManagerId(request.ManagerId.Value);
        }

        // 4. Adds the project to the repository using the provided abstraction.
        await _projectRepository.UpdateAsync(project);
        // 5. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return project.Id;
    }
}