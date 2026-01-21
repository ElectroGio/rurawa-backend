using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using MediatR;

namespace Application.Activities.Commands.UnassignUserFromActivity;

internal sealed class UnassignUserFromActivityCommandHandler : ICommandHandler<UnassignUserFromActivityCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IActivityRepository _activityRepository;
    private readonly IUserRepository _userRepository;

    public UnassignUserFromActivityCommandHandler(
        IUnitOfWork unitOfWork,
        IActivityRepository activityRepository,
        IUserRepository userRepository)
    {
        _unitOfWork = unitOfWork;
        _activityRepository = activityRepository;
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(UnassignUserFromActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await _activityRepository.GetByIdAsync(request.ActivityId);
        if (activity == null) throw new Exception("Activity not found");

        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null) throw new Exception("User not found");

        activity.UnassignUser(user);
        user.RemoveActivity(activity);

        await _activityRepository.UpdateAsync(activity);
        await _userRepository.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}
