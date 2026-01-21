using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Activities.Commands.CreateActivity;

internal class CreateActivityCommandHandler: ICommandHandler<CreateActivityCommand, Guid>
{
    
    private readonly IUnitOfWork _unitOfWork;
    private readonly IActivityRepository _activityRepository;

    public CreateActivityCommandHandler(IUnitOfWork unitOfWork, IActivityRepository activityRepository)
    {
        _unitOfWork = unitOfWork;
        _activityRepository = activityRepository;
    }

    public async Task<Guid> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
    {
        // 1. Creates a new instance of the `Activity` entity using the data from the command.
        var activity = new Activity(
            request.Name,
            request.Description,
            request.Type,
            request.StartDate, 
            request.EndDate,
            request.ProjectId);
        
        // 2. Adds the project to the repository using the provided abstraction.
        await _activityRepository.AddAsync(activity);
        // 3. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return activity.Id;
    }
}