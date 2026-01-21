using Application.Abstractions.Messaging;

namespace Application.WorkZones.Queries.GetWorkZonesByProjectId;

public sealed record GetWorkZonesByProjectIdQuery(Guid ProjectId) : IQuery<List<Application.WorkZones.DTOs.WorkZoneResponse>>;
