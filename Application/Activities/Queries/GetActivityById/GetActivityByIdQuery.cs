using System.Diagnostics;
using Application.Abstractions.Messaging;
using Application.Projects.DTOs;

namespace Application.Activities.Queries.GetActivityById;

public sealed record GetActivityByIdQuery(Guid Id):IQuery<Activity>, IQuery<ProjectResponse>;