using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Exceptions;

namespace Application.Activities.Commands.UpdateActivity;

internal sealed class UpdateActivityCommandHandler: ICommandHandler<UpdateActivityCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IActivityRepository _activityRepository;

    public UpdateActivityCommandHandler(IUnitOfWork unitOfWork, IActivityRepository activityRepository)
    {
        _unitOfWork = unitOfWork;
        _activityRepository = activityRepository;
    }

    public async Task<Guid> Handle(UpdateActivityCommand request, CancellationToken cancellationToken)
    {
        // 1. Try to find an activity with the id sent.
        var activity = await _activityRepository.GetByIdAsync(request.Id);

        if (activity is null) throw new ActivityNotFoundException(request.Id);

        // 2. Update each property sent into request.
        if (request.Name is not null)
            activity.UpdateName(request.Name);
        
        if (request.Description is not null)
            activity.UpdateDescription(request.Description);
        
        if (request.StartDate.HasValue)
            activity.UpdateStartDate(request.StartDate.Value);

        if (request.EndDate is not null)
            activity.UpdateEndDate(request.EndDate.Value);

        if(request.Type is not null)
            activity.UpdateType(request.Type);
        
        // 4. Adds the activity to the repository using the provided abstraction.
        await _activityRepository.UpdateAsync(activity);
        // 5. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return activity.Id;
    }
    
}