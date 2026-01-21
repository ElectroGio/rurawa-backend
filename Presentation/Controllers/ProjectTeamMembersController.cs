using Application.ProjectTeamMembers.Commands.CreateProjectTeamMember;
using Application.ProjectTeamMembers.DTOs;
using Application.ProjectTeamMembers.Queries.GetProjectTeamMembers;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Authorize]
[ApiController]
[Route("api/projectteammembers")]
public class ProjectTeamMembersController : ControllerBase
{
    private readonly ISender _sender;

    public ProjectTeamMembersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProjectId(Guid projectId, CancellationToken cancellationToken)
    {
        var query = new GetProjectTeamMembersQuery(projectId);
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectTeamMemberRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateProjectTeamMemberCommand>();
        var memberId = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetByProjectId), new { projectId = request.ProjectId }, memberId);
    }
}
