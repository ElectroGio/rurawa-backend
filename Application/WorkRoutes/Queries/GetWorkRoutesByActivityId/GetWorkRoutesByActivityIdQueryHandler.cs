using Application.Abstractions.Messaging;
using Application.WorkRoutes.DTOs;
using Domain.Abstractions;

namespace Application.WorkRoutes.Queries.GetWorkRoutesByActivityId;

public class GetWorkRoutesByActivityIdQueryHandler : IQueryHandler<GetWorkRoutesByActivityIdQuery, List<WorkRouteResponse>>
{
    private readonly IWorkRouteRepository _workRouteRepository;

    public GetWorkRoutesByActivityIdQueryHandler(IWorkRouteRepository workRouteRepository)
    {
        _workRouteRepository = workRouteRepository;
    }

    public async Task<List<WorkRouteResponse>> Handle(GetWorkRoutesByActivityIdQuery request, CancellationToken cancellationToken)
    {
        var workRoutes = await _workRouteRepository.GetByActivityIdAsync(request.ActivityId, cancellationToken);

        return workRoutes.Select(wr => new WorkRouteResponse(
            wr.Id,
            wr.ActivityId,
            wr.TechnicianId,
            wr.AssignedVeredas,
            wr.FarmsCount,
            wr.FarmersCount,
            wr.MapRoute,
            wr.Technician != null ? new TechnicianInfo(
                wr.Technician.Id,
                wr.Technician.FirstName,
                wr.Technician.LastName,
                wr.Technician.Emails.FirstOrDefault()?.EmailAddress ?? ""
            ) : null
        )).ToList();
    }
}
