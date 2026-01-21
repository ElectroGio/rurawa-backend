using Application.Abstractions.Messaging;
using Application.WorkRoutes.DTOs;

namespace Application.WorkRoutes.Queries.GetWorkRoutesByActivityId;

public sealed record GetWorkRoutesByActivityIdQuery(Guid ActivityId) : IQuery<List<WorkRouteResponse>>;
