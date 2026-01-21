using Application.WorkZones.Commands.CreateWorkZone;
using Application.WorkZones.DTOs;
using Application.WorkZones.Queries.GetWorkZonesByProjectId;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Authorize]
[ApiController]
[Route("api/workzones")]
public class WorkZonesController : ControllerBase
{
    private readonly ISender _sender;

    public WorkZonesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProjectId(Guid projectId, CancellationToken cancellationToken)
    {
        var query = new GetWorkZonesByProjectIdQuery(projectId);
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkZoneRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateWorkZoneCommand>();
        var workZoneId = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetByProjectId), new { projectId = request.ProjectId }, workZoneId);
    }
}
