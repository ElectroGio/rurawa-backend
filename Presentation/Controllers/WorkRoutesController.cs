using Application.WorkRoutes.Commands.CreateWorkRoute;
using Application.WorkRoutes.DTOs;
using Application.WorkRoutes.Queries.GetWorkRoutesByActivityId;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Authorize]
[ApiController]
[Route("api/workroutes")]
public class WorkRoutesController : ControllerBase
{
    private readonly ISender _sender;

    public WorkRoutesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("activity/{activityId:guid}")]
    public async Task<IActionResult> GetByActivityId(Guid activityId, CancellationToken cancellationToken)
    {
        var query = new GetWorkRoutesByActivityIdQuery(activityId);
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkRouteRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateWorkRouteCommand>();
        var routeId = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetByActivityId), new { activityId = request.ActivityId }, routeId);
    }
}
