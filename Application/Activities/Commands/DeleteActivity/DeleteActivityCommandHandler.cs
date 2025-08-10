using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using MediatR;

namespace Application.Activities.Commands.DeleteActivity;

public class DeleteActivityCommandHandler: ICommandHandler<DeleteActivityCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IActivityRepository _activityRepository;

    public DeleteActivityCommandHandler(IUnitOfWork unitOfWork, IActivityRepository activityRepository)
    {
        _unitOfWork = unitOfWork;
        _activityRepository = activityRepository;
    }

    public async Task<Unit> Handle(DeleteActivityCommand request, CancellationToken cancellationToken)
    {
        // 1. Delete the document by id.
        await _activityRepository.DeleteAsync(request.Id);
        // 2. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}