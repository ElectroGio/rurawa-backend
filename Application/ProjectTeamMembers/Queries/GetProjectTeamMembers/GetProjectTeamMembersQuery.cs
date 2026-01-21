using Application.Abstractions.Messaging;
using Application.ProjectTeamMembers.DTOs;

namespace Application.ProjectTeamMembers.Queries.GetProjectTeamMembers;

public sealed record GetProjectTeamMembersQuery(Guid ProjectId) : IQuery<List<ProjectTeamMemberResponse>>;
