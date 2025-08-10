using Application.Authentication.Commands.ConfirmForgotPassword;
using Application.Authentication.Commands.ForgotPassword;
using Application.Authentication.Commands.SignIn;
using Application.Authentication.Commands.SignUp;
using Application.Authentication.DTOs;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

/// <summary>
/// Represents the authentication controller.
/// </summary>
public sealed class AuthenticationController : ApiController
{
    /// <summary>
    /// Registers a company and user based on the specified request.
    /// </summary>
    /// <param name="request">The sign-up request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created user.</returns>
    [HttpPost("signup")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(SignUpAsync))]
    public async Task<IActionResult> SignUpAsync(
        [FromBody] SignUpRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<SignUpCommand>();
        var permissionId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(SignUpAsync), new { permissionId }, permissionId);
    }
    
    /// <summary>
    /// Authenticates a user based on the provided signin request.
    /// </summary>
    /// <param name="request">The sign-in request containing user credentials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="TokenResponse"/> with the access and refresh tokens if authentication is successful.</returns>
    [HttpPost("signin")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(SignInAsync))]
    public async Task<IActionResult> SignInAsync(
        [FromBody] SignInRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<SignInCommand>();
        var permissionId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(SignInAsync), new { permissionId }, permissionId);
    }
    
    /// <summary>
    /// Initiates the password reset process for the specified user by sending a password reset code.
    /// </summary>
    /// <param name="request">The forgot password request containing username.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A status indicating if the request was successful.
    /// Returns 200 OK if the password reset was successfully initiated, or 400 Bad Request if the request is invalid.
    /// </returns>
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(ForgotPasswordAsync))]
    public async Task<IActionResult> ForgotPasswordAsync(
        [FromBody] ForgotPasswordRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<ForgotPasswordCommand>();
        var permissionId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ForgotPasswordAsync), new { permissionId }, permissionId);
    }
    
    /// <summary>
    /// Completes the password reset process by confirming the reset code and setting a new password.
    /// </summary>
    /// <param name="request">The confirm forgot password request, including the username, new password, and confirmation code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A status indicating if the password reset confirmation was successful.
    /// Returns 200 OK if the password was successfully reset, or 400 Bad Request if the confirmation code is invalid or expired.
    /// </returns>
    [HttpPost("confirm-forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(ConfirmForgotPasswordAsync))]
    public async Task<IActionResult> ConfirmForgotPasswordAsync(
        [FromBody] ConfirmForgotPasswordRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<ConfirmForgotPasswordCommand>();
        var permissionId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ConfirmForgotPasswordAsync), new { permissionId }, permissionId);
    }
}