using Application.Abstractions.Messaging;
using Application.Common.Models;
using Application.Projects.DTOs;


namespace Application.Projects.Queries.GetProjects;

public sealed record GetProjectsQuery(
    int PageSize,
    int PageNumber) : IQuery<PaginatedResponse<ProjectResponse>>;