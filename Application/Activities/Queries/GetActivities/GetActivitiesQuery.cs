using Application.Abstractions.Messaging;
using Application.Activities.DTOs;
using Application.Common.Models;

namespace Application.Activities.Queries.GetActivities;

public sealed record GetActivitiesQuery(
    int PageSize,
    int PageNumber) : IQuery<PaginatedResponse<ActivityResponse>>;