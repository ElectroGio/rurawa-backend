using Application.Abstractions.Messaging;
using Application.Interfaces;
using Application.Projects.Commands.CreateProject;
using Domain.Abstractions;
using Domain.Exceptions;
using MediatR;

namespace Application.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler : ICommandHandler<DeleteProjectCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProjectRepository _projectRepository;

    public DeleteProjectCommandHandler(
        IUnitOfWork unitOfWork, IProjectRepository projectRepository
    )
    {
        _unitOfWork = unitOfWork;
        _projectRepository = projectRepository;
    }

    public async Task<Unit> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        // 1. Try to find the document to delete
        // var project = await _projectRepository.GetByIdAsync(request.Id);
        //
        // if (project is null)
        // {
        //     throw new ProjectNotFoundException(request.Id);
        // }

        // 2. Put "IsDeleted" property in true
        await _projectRepository.DeleteAsync(request.Id);
        // 3. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}