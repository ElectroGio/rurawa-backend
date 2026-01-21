using Application.Abstractions.Messaging;

namespace Application.ProjectTeamMembers.Commands.CreateProjectTeamMember;

public record CreateProjectTeamMemberCommand(
    Guid ProjectId,
    Guid UserId,
    string Role) : ICommand<Guid>;
