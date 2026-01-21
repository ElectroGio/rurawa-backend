using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.WorkRoutes.Commands.CreateWorkRoute;

internal sealed class CreateWorkRouteCommandHandler : ICommandHandler<CreateWorkRouteCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkRouteRepository _workRouteRepository;

    public CreateWorkRouteCommandHandler(
        IUnitOfWork unitOfWork,
        IWorkRouteRepository workRouteRepository)
    {
        _unitOfWork = unitOfWork;
        _workRouteRepository = workRouteRepository;
    }

    public async Task<Guid> Handle(CreateWorkRouteCommand request, CancellationToken cancellationToken)
    {
        var workRoute = new WorkRoute(
            request.ActivityId,
            request.TechnicianId,
            request.AssignedVeredas,
            request.FarmsCount,
            request.FarmersCount,
            request.MapRoute);

        _workRouteRepository.Add(workRoute);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return workRoute.Id;
    }
}
