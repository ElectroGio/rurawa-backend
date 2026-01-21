using Application.Abstractions.Messaging;
using Application.Activities.DTOs;

namespace Application.Activities.Queries.GetActivitiesByProjectId;

public sealed record GetActivitiesByProjectIdQuery(Guid ProjectId) : IQuery<List<ActivityResponse>>;
