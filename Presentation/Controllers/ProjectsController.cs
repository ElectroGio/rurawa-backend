using System.Diagnostics;
using Application.Common.Models;
using Application.Projects.Commands.CreateProject;
using Application.Projects.Commands.DeleteProject;
using Application.Projects.Commands.UpdateProject;
using Application.Projects.DTOs;
using Application.Projects.Queries.GetProjectById;
using Application.Projects.Queries.GetProjects;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

public sealed class ProjectsController : ApiController
{
    
    /// <summary>
    /// Retrieves a list of projects.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of projects.</returns>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ProjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectsAsync(
        CancellationToken cancellationToken,
        [FromQuery] int pageSize = 10,
        [FromQuery] int pageNumber = 1
    )
    {
        // 1. Creates the query with the parameters.
        var query = new GetProjectsQuery(pageSize, pageNumber);
        // 2. Sends the Query to the corresponding handler through MediatR.
        var permission = await Sender.Send(query, cancellationToken);
        // 3. Return 200 response with the retrieved data.
        return Ok(permission);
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
    public async Task<IActionResult> GetProjectByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        // 1. Creates the query with the parameters to search by id.
        var query = new GetProjectByIdQuery(id);
        // 2. Sends the Query to the corresponding handler through MediatR.
        var permission = await Sender.Send(query, cancellationToken);
        return Ok(permission);
    }
    
    /// <summary>
    /// Creates a new project based on the specified request.
    /// </summary>
    /// <param name="request">The create project request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created project.</returns>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProjectAsync(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken
    )
    {
        // 1. Converts the request into a command to be processed by the corresponding handler.
        var command = request.Adapt<CreateProjectCommand>();
        // 2. Sends the command via MediatR so the handler creates the project and returns the ID.
        var permissionId = await Sender.Send(command, cancellationToken);
        // 3. Returns an HTTP 201 Created response with the URL of the newly created resource.
        return CreatedAtAction(nameof(CreateProjectAsync), new { permissionId }, permissionId);
    }
    
    /// <summary>
    /// Updates a project based on the specified request.
    /// </summary>
    /// <param name="id">The project identifier.</param>
    /// <param name="request">The update project request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the updated project.</returns>
    [Authorize]
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(UpdateProjectAsync))]
    public async Task<IActionResult> UpdateProjectAsync(
        Guid id,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<UpdateProjectCommand>() with { Id = id };
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
    
    /// <summary>
    /// Delete a project based on the specified request.
    /// </summary>
    /// <param name="id">The project identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the deleted project.</returns>
    [Authorize]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(DeleteProjectAsync))]
    public async Task<IActionResult> DeleteProjectAsync(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        // 1. Creates the query with the parameters to search by id.
        var command = new DeleteProjectCommand(id);
        
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
}