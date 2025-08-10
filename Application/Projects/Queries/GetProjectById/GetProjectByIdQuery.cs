using Application.Abstractions.Messaging;
using Application.Projects.DTOs;

namespace Application.Projects.Queries.GetProjectById;

public sealed  record GetProjectByIdQuery(Guid Id):IQuery<ProjectResponse>
{
    
}