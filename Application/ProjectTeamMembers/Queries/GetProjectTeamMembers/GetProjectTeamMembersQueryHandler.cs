using Application.Abstractions.Messaging;
using Application.ProjectTeamMembers.DTOs;
using Domain.Abstractions;

namespace Application.ProjectTeamMembers.Queries.GetProjectTeamMembers;

public class GetProjectTeamMembersQueryHandler : IQueryHandler<GetProjectTeamMembersQuery, List<ProjectTeamMemberResponse>>
{
    private readonly IProjectTeamMemberRepository _teamMemberRepository;

    public GetProjectTeamMembersQueryHandler(IProjectTeamMemberRepository teamMemberRepository)
    {
        _teamMemberRepository = teamMemberRepository;
    }

    public async Task<List<ProjectTeamMemberResponse>> Handle(GetProjectTeamMembersQuery request, CancellationToken cancellationToken)
    {
        var teamMembers = await _teamMemberRepository.GetByProjectIdAsync(request.ProjectId, cancellationToken);

        return teamMembers.Select(tm => new ProjectTeamMemberResponse(
            tm.Id,
            tm.ProjectId,
            tm.UserId,
            tm.Role,
            tm.User != null ? new UserInfo(
                tm.User.Id,
                tm.User.FirstName,
                tm.User.LastName,
                tm.User.Emails.FirstOrDefault()?.EmailAddress ?? "",
                null
            ) : null
        )).ToList();
    }
}
