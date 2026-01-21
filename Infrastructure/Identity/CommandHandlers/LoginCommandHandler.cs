using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Authentication.Commands.Login;
using Application.Authentication.DTOs;
using Application.Interfaces;
using Domain.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.CommandHandlers;

public class LoginCommandHandler : ICommandHandler<LoginCommand, AuthResponse>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IUserRepository _userRepository;

    public LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IUserRepository userRepository)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _userRepository = userRepository;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);

        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Check if account is locked out
        if (await _userManager.IsLockedOutAsync(user))
        {
            throw new UnauthorizedAccessException("Account is locked due to multiple failed login attempts");
        }

        // Get CompanyId from Domain User
        Guid? companyId = null;
        if (user.DomainUserId.HasValue)
        {
            var domainUser = await _userRepository.GetByIdAsync(user.DomainUserId.Value);
            companyId = domainUser?.CompanyId;
        }

        // Generate tokens
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles
        );
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Store refresh token
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return new AuthResponse(
            accessToken,
            refreshToken,
            user.Id,
            user.Email!,
            roles.ToList(),
            user.IsPhoneVerified,
            companyId
        );
    }
}
