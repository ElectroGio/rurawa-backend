using Application.Groups.Commands.CreateGroup;
using Application.Groups.Commands.AddUserToGroup;
using Application.Groups.Commands.RemoveUserFromGroup;
using Application.Groups.DTOs;
using Application.Groups.Queries.GetGroups;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

/// <summary>
/// Represents the group controller.
/// </summary>
[Authorize]
public sealed class GroupsController : ApiController
{
    /// <summary>
    /// Retrieves a list of groups associated with the specified company.
    /// </summary>
    /// <param name="companyId">The identifier of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of groups.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<GroupResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGroupsAsync(
        [FromQuery] Guid companyId,
        CancellationToken cancellationToken
    )
    {
        var query = new GetGroupsQuery(companyId);
        var groups = await Sender.Send(query, cancellationToken);
        return Ok(groups);
    }

    /// <summary>
    /// Creates a new group.
    /// </summary>
    /// <param name="request">The create group request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created group.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateGroupAsync(
        
        [FromBody] GroupRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = new CreateGroupCommand(request.Name, request.Description, request.CompanyId);
        var groupId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(CreateGroupAsync), new { groupId }, groupId);
    }

    /// <summary>
    /// Adds a user to a group.
    /// </summary>
    /// <param name="groupId">The group identifier.</param>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Success status.</returns>
    [HttpPost("{groupId}/users/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddUserToGroupAsync(
        Guid groupId,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var command = new AddUserToGroupCommand(groupId, userId);
        await Sender.Send(command, cancellationToken);
        return Ok(new { message = "Usuario agregado al grupo exitosamente." });
    }

    /// <summary>
    /// Removes a user from a group.
    /// </summary>
    /// <param name="groupId">The group identifier.</param>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Success status.</returns>
    [HttpDelete("{groupId}/users/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveUserFromGroupAsync(
        Guid groupId,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var command = new RemoveUserFromGroupCommand(groupId, userId);
        await Sender.Send(command, cancellationToken);
        return Ok(new { message = "Usuario removido del grupo exitosamente." });
    }
}
