using Application.Roles.Commands.CreateRole;
using Application.Roles.DTOs;
using Application.Roles.Queries.GetRoles;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

/// <summary>
/// Represents the role controller.
/// </summary>
public sealed class RolesController : ApiController
{
    /// <summary>
    /// Gets the roles of the specified company identifier, if it exists.
    /// </summary>
    /// <param name="companyId">The company identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The roles of the specified company identifier, if it exists.</returns>
    [Authorize]
    [HttpGet("{companyId}")]
    [ProducesResponseType(typeof(List<RoleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRolesAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var query = new GetRolesQuery(companyId);
        var permissionType = await Sender.Send(query, cancellationToken);
        return Ok(permissionType);
    }

    /// <summary>
    /// Creates a new role based on the specified request.
    /// </summary>
    /// <param name="request">The create role request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created role.</returns>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(CreateRoleAsync))]
    public async Task<IActionResult> CreateRoleAsync(
        [FromBody] CreateRoleRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<CreateRoleCommand>();
        var permissionTypeId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(CreateRoleAsync), new { permissionTypeId }, permissionTypeId);
    }
}