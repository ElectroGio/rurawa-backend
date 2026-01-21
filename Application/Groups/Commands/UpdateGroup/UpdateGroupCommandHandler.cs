using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using MediatR;

namespace Application.Groups.Commands.UpdateGroup;

internal sealed class UpdateGroupCommandHandler : ICommandHandler<UpdateGroupCommand, Unit>
{
    private readonly IGroupRepository _groupRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateGroupCommandHandler(IGroupRepository groupRepository, IUnitOfWork unitOfWork)
    {
        _groupRepository = groupRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByIdAsync(request.GroupId);
        
        if (group == null)
        {
            throw new InvalidOperationException($"Group with ID '{request.GroupId}' not found.");
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            group.UpdateName(request.Name);
        }

        if (request.Description != null)
        {
            group.UpdateDescription(request.Description);
        }

        await _groupRepository.UpdateAsync(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}
