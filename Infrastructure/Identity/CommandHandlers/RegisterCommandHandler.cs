using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Authentication.Commands.Register;
using Application.Authentication.DTOs;
using Domain.Abstractions;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.CommandHandlers;

public class RegisterCommandHandler : ICommandHandler<RegisterCommand, AuthResponse>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IUserRepository _userRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly ISmsVerificationService _smsVerificationService;

    public RegisterCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IUserRepository userRepository,
        ICompanyRepository companyRepository,
        ISmsVerificationService smsVerificationService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _userRepository = userRepository;
        _companyRepository = companyRepository;
        _smsVerificationService = smsVerificationService;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Check if company exists
        var company = await _companyRepository.GetByIdAsync(request.CompanyId);
        if (company == null)
        {
            throw new Exception("Company not found");
        }

        // Check if user already exists
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new Exception("User with this email already exists");
        }

        // Create domain user
        var domainUser = new User(
            request.FirstName,
            request.LastName,
            request.DocumentNumber,
            request.CountryCode,
            request.PhoneNumber,
            request.CompanyId
        );

        await _userRepository.AddAsync(domainUser);

        // Create identity user
        var identityUser = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = $"{request.CountryCode}{request.PhoneNumber}",
            DomainUserId = domainUser.Id,
            EmailConfirmed = true // Set to false if you want email confirmation
        };

        var result = await _userManager.CreateAsync(identityUser, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Failed to create user: {errors}");
        }

        // Assign default role
        await _userManager.AddToRoleAsync(identityUser, "User");

        // Send phone verification code
        var verificationCode = await _smsVerificationService.SendVerificationCodeAsync(
            identityUser.PhoneNumber, 
            cancellationToken
        );

        // Store verification code
        identityUser.PhoneVerificationCode = verificationCode;
        identityUser.PhoneVerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(identityUser);

        // Generate tokens
        var roles = await _userManager.GetRolesAsync(identityUser);
        var accessToken = _jwtService.GenerateAccessToken(
            identityUser.Id,
            identityUser.Email!,
            roles
        );
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Store refresh token
        identityUser.RefreshToken = refreshToken;
        identityUser.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(identityUser);

        return new AuthResponse(
            accessToken,
            refreshToken,
            identityUser.Id,
            identityUser.Email!,
            roles.ToList(),
            false, // Phone not verified yet
            domainUser.CompanyId
        );
    }
}
