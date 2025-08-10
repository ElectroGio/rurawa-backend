using Application.Common.Models;
using Application.Users.Commands.CreateUser;
using Application.Users.Commands.DeleteUser;
using Application.Users.Commands.UpdateUser;
using Application.Users.DTOs;
using Application.Users.Queries.GetUserById;
using Application.Users.Queries.GetUsers;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

/// <summary>
/// Represents the user controller.
/// </summary>
public sealed class UsersController : ApiController
{
    /// <summary>
    /// Retrieves a list of users associated with the specified company identifier.
    /// </summary>
    /// <param name="companyId">The identifier of the company to filter users by. If null, all users are retrieved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of users associated with the specified company identifier.</returns>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUsersAsync(
        [FromQuery] Guid? companyId,
        CancellationToken cancellationToken,
        [FromQuery] int pageSize = 10,
        [FromQuery] int pageNumber = 1
    )
    {
        var query = new GetUsersQuery(companyId, pageSize, pageNumber);
        var permission = await Sender.Send(query, cancellationToken);
        return Ok(permission);
    }
    
    /// <summary>
    /// Gets the user with the specified identifier, if it exists.
    /// </summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The user with the specified identifier, if it exists.</returns>
    [Authorize]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(id);
        var permission = await Sender.Send(query, cancellationToken);
        return Ok(permission);
    }

    /// <summary>
    /// Creates a new user based on the specified request.
    /// </summary>
    /// <param name="request">The create user request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created user.</returns>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(CreateUserAsync))]
    public async Task<IActionResult> CreateUserAsync(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<CreateUserCommand>();
        var permissionId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(CreateUserAsync), new { permissionId }, permissionId);
    }

    /// <summary>
    /// Updates a user based on the specified request.
    /// </summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="request">The update user request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the updated user.</returns>
    [Authorize]
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(UpdateUserAsync))]
    public async Task<IActionResult> UpdateUserAsync(
        Guid id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<UpdateUserCommand>() with { Id = id };
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
    
    /// <summary>
    /// Delete a user based on the specified request.
    /// </summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the deleted user.</returns>
    [Authorize]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(DeleteUserAsync))]
    public async Task<IActionResult> DeleteUserAsync(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        // 1. Creates the query with the parameters to search by id.
        var command = new DeleteUserCommand(id);
        
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
}