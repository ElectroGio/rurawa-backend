using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.ProjectTeamMembers.Commands.CreateProjectTeamMember;

internal sealed class CreateProjectTeamMemberCommandHandler : ICommandHandler<CreateProjectTeamMemberCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProjectTeamMemberRepository _teamMemberRepository;

    public CreateProjectTeamMemberCommandHandler(
        IUnitOfWork unitOfWork,
        IProjectTeamMemberRepository teamMemberRepository)
    {
        _unitOfWork = unitOfWork;
        _teamMemberRepository = teamMemberRepository;
    }

    public async Task<Guid> Handle(CreateProjectTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var teamMember = new ProjectTeamMember(
            request.ProjectId,
            request.UserId,
            request.Role);

        _teamMemberRepository.Add(teamMember);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return teamMember.Id;
    }
}
