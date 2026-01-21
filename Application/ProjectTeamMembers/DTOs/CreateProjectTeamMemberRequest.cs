namespace Application.ProjectTeamMembers.DTOs;

public sealed record CreateProjectTeamMemberRequest(
    Guid ProjectId,
    Guid UserId,
    string Role
);
