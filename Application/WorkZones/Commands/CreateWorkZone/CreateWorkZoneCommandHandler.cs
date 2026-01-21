using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.WorkZones.Commands.CreateWorkZone;

internal sealed class CreateWorkZoneCommandHandler : ICommandHandler<CreateWorkZoneCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkZoneRepository _workZoneRepository;

    public CreateWorkZoneCommandHandler(
        IUnitOfWork unitOfWork,
        IWorkZoneRepository workZoneRepository)
    {
        _unitOfWork = unitOfWork;
        _workZoneRepository = workZoneRepository;
    }

    public async Task<Guid> Handle(CreateWorkZoneCommand request, CancellationToken cancellationToken)
    {
        var workZone = new WorkZone(
            request.ProjectId,
            request.Name,
            request.Municipality,
            request.Department,
            request.Veredas,
            request.MapCoordinates);

        _workZoneRepository.Add(workZone);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return workZone.Id;
    }
}
