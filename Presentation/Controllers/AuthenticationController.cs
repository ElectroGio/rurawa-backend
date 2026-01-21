using Application.Authentication.Commands.ConfirmForgotPassword;
using Application.Authentication.Commands.ForgotPassword;
using Application.Authentication.Commands.Login;
using Application.Authentication.Commands.Register;
using Application.Authentication.Commands.RefreshToken;
using Application.Authentication.Commands.ResendVerificationCode;
using Application.Authentication.Commands.ResetPassword;
using Application.Authentication.Commands.SignIn;
using Application.Authentication.Commands.SignUp;
using Application.Authentication.Commands.VerifyPhone;
using Application.Authentication.DTOs;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

/// <summary>
/// Represents the authentication controller.
/// </summary>
public sealed class AuthenticationController : ApiController
{
    /// <summary>
    /// Registers a new user with the specified request.
    /// </summary>
    /// <param name="request">The register request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The user ID.</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(RegisterAsync))]
    public async Task<IActionResult> RegisterAsync(
        [FromBody] SignUpRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<SignUpCommand>();
        var userId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(RegisterAsync), new { id = userId, message = "Usuario registrado exitosamente." });
    }

    /// <summary>
    /// Authenticates a user based on the provided login request.
    /// </summary>
    /// <param name="request">The login request containing user credentials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An <see cref="AuthResponse"/> with the access and refresh tokens if authentication is successful.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(LoginAsync))]
    public async Task<IActionResult> LoginAsync(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<LoginCommand>();
        var response = await Sender.Send(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Initiates the password reset process for the specified user by sending a password reset code.
    /// </summary>
    /// <param name="request">The forgot password request containing email.</param>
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
        await Sender.Send(command, cancellationToken);
        return Ok(new { message = "Si el correo existe, recibirás un enlace para restablecer tu contraseña." });
    }

    /// <summary>
    /// Completes the password reset process by confirming the reset code and setting a new password.
    /// </summary>
    /// <param name="request">The reset password request, including the email, token, and new password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A status indicating if the password reset was successful.
    /// Returns 200 OK if the password was successfully reset, or 400 Bad Request if the token is invalid or expired.
    /// </returns>
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(ResetPasswordAsync))]
    public async Task<IActionResult> ResetPasswordAsync(
        [FromBody] ResetPasswordRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<ResetPasswordCommand>();
        await Sender.Send(command, cancellationToken);
        return Ok(new { message = "Contraseña restablecida exitosamente." });
    }

    /// <summary>
    /// Verifies the phone number with the provided verification code.
    /// </summary>
    /// <param name="request">The verify phone request containing user ID and code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A status indicating if the phone verification was successful.
    /// </returns>
    [HttpPost("verify-phone")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(VerifyPhoneAsync))]
    public async Task<IActionResult> VerifyPhoneAsync(
        [FromBody] VerifyPhoneRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<VerifyPhoneCommand>();
        var result = await Sender.Send(command, cancellationToken);
        return Ok(new { verified = result, message = "Teléfono verificado exitosamente." });
    }

    /// <summary>
    /// Resends the phone verification code.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A status indicating if the code was resent successfully.
    /// </returns>
    [HttpPost("resend-verification-code/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(ResendVerificationCodeAsync))]
    public async Task<IActionResult> ResendVerificationCodeAsync(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var command = new ResendVerificationCodeCommand(userId);
        await Sender.Send(command, cancellationToken);
        return Ok(new { message = "Código de verificación reenviado." });
    }

    /// <summary>
    /// Refreshes the access token using a refresh token.
    /// </summary>
    /// <param name="request">The refresh token request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A <see cref="TokenResponse"/> with new access and refresh tokens.
    /// </returns>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ActionName(nameof(RefreshTokenAsync))]
    public async Task<IActionResult> RefreshTokenAsync(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<RefreshTokenCommand>();
        var response = await Sender.Send(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Gets the current authenticated user information.
    /// </summary>
    /// <returns>The current user information.</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var roles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new
        {
            userId,
            email,
            roles
        });
    }
}