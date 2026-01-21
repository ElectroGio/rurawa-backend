using Application.Activities.Commands.AssignUserToActivity;
using Application.Activities.Commands.CreateActivity;
using Application.Activities.Commands.DeleteActivity;
using Application.Activities.Commands.UnassignUserFromActivity;
using Application.Activities.Commands.UpdateActivity;
using Application.Activities.DTOs;
using Application.Activities.Queries.GetActivities;
using Application.Activities.Queries.GetActivityById;
using Application.Activities.Queries.GetActivitiesByProjectId;
using Application.Common.Models;
using Application.Projects.Commands.CreateProject;
using Application.Projects.DTOs;
using Application.Projects.Queries.GetProjectById;
using Application.Projects.Queries.GetProjects;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

public class ActivitiesController: ApiController
{
    /// <summary>
    /// Retrieves a list of activities.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of activities.</returns>
    // [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ActivityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActivitiesAsync(
        CancellationToken cancellationToken,
        [FromQuery] int pageSize = 10,
        [FromQuery] int pageNumber = 1
    )
    {
        // 1. Creates the query with the parameters.
        var query = new GetActivitiesQuery(pageSize, pageNumber);
        // 2. Sends the Query to the corresponding handler through MediatR.
        var permission = await Sender.Send(query, cancellationToken);
        // 3. Return 200 response with the retrieved data.
        return Ok(permission);
    }
    
    /// <summary>
    /// Gets all activities for a specific project.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of activities for the specified project.</returns>
    [Authorize]
    [HttpGet("project/{projectId}")]
    [ProducesResponseType(typeof(List<ActivityResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivitiesByProjectIdAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var query = new GetActivitiesByProjectIdQuery(projectId);
        var activities = await Sender.Send(query, cancellationToken);
        return Ok(activities);
    }
    
    /// <summary>
    /// Gets the project with the specified identifier, if it exists.
    /// </summary>
    /// <param name="id">The project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The project with the specified identifier, if it exists.</returns>
    [Authorize]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActivityByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        // 1. Creates the query with the parameters to search by id.
        var query = new GetActivityByIdQuery(id);
        // 2. Sends the Query to the corresponding handler through MediatR.
        var permission = await Sender.Send(query, cancellationToken);
        return Ok(permission);
    }
    
    /// <summary>
    /// Creates a new activity based on the specified request.
    /// </summary>
    /// <param name="request">The create activity request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created activity.</returns>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateActivityAsync(
        [FromBody] CreateActivityRequest request,
        CancellationToken cancellationToken
    )
    {
        // 1. Converts the request into a command to be processed by the corresponding handler.
        var command = request.Adapt<CreateActivityCommand>();
        // 2. Sends the command via MediatR so the handler creates the project and returns the ID.
        var permissionId = await Sender.Send(command, cancellationToken);
        // 3. Returns an HTTP 201 Created response with the URL of the newly created resource.
        return CreatedAtAction(nameof(CreateActivityAsync), new { permissionId }, permissionId);
    }
    
    /// <summary>
    /// Updates an activity based on the specified request.
    /// </summary>
    /// <param name="id">The activity identifier.</param>
    /// <param name="request">The update activity request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the updated activity.</returns>
    [Authorize]
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(UpdateActivityAsync))]
    public async Task<IActionResult> UpdateActivityAsync(
        Guid id,
        [FromBody] UpdateActivityRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<UpdateActivityCommand>() with { Id = id };
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
    
    /// <summary>
    /// Delete an activity based on the specified request.
    /// </summary>
    /// <param name="id">The activity identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the deleted activity.</returns>
    [Authorize]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(DeleteActivityAsync))]
    public async Task<IActionResult> DeleteActivityAsync(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        // 1. Creates the query with the parameters to search by id.
        var command = new DeleteActivityCommand(id);
        
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
    
    /// <summary>
    /// Assigns a user to an activity.
    /// </summary>
    /// <param name="id">The activity identifier.</param>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [Authorize]
    [HttpPost("{id}/users/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignUserToActivityAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var command = new AssignUserToActivityCommand(id, userId);
        await Sender.Send(command, cancellationToken);
        return Ok();
    }
    
    /// <summary>
    /// Unassigns a user from an activity.
    /// </summary>
    /// <param name="id">The activity identifier.</param>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [Authorize]
    [HttpDelete("{id}/users/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnassignUserFromActivityAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var command = new UnassignUserFromActivityCommand(id, userId);
        await Sender.Send(command, cancellationToken);
        return Ok();
    }
}