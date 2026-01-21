using Application.Abstractions.Messaging;
using Application.WorkZones.DTOs;
using Domain.Abstractions;

namespace Application.WorkZones.Queries.GetWorkZonesByProjectId;

public class GetWorkZonesByProjectIdQueryHandler : IQueryHandler<GetWorkZonesByProjectIdQuery, List<WorkZoneResponse>>
{
    private readonly IWorkZoneRepository _workZoneRepository;

    public GetWorkZonesByProjectIdQueryHandler(IWorkZoneRepository workZoneRepository)
    {
        _workZoneRepository = workZoneRepository;
    }

    public async Task<List<WorkZoneResponse>> Handle(GetWorkZonesByProjectIdQuery request, CancellationToken cancellationToken)
    {
        var workZones = await _workZoneRepository.GetByProjectIdAsync(request.ProjectId, cancellationToken);

        return workZones.Select(wz => new WorkZoneResponse(
            wz.Id,
            wz.ProjectId,
            wz.Name,
            wz.Municipality,
            wz.Department,
            wz.Veredas,
            wz.MapCoordinates
        )).ToList();
    }
}
