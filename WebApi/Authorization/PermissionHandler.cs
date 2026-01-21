using System.Security.Claims;
using Domain.Abstractions;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace WebApi.Authorization;

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserRepository _userRepository;

    public PermissionHandler(
        UserManager<ApplicationUser> userManager,
        IUserRepository userRepository)
    {
        _userManager = userManager;
        _userRepository = userRepository;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return;
        }

        var user = await _userManager.FindByIdAsync(userIdClaim.Value);
        if (user == null || !user.DomainUserId.HasValue)
        {
            return;
        }

        var domainUser = await _userRepository.GetUserWithRolesAsync(user.DomainUserId.Value);
        if (domainUser == null)
        {
            return;
        }

        // Check if user has the required permission in any of their roles
        var hasPermission = domainUser.Roles.Any(role => HasPermission(role.Permissions, requirement.Permission));

        if (hasPermission)
        {
            context.Succeed(requirement);
        }
    }

    private bool HasPermission(Domain.Entities.JsonModels.Permissions permissions, string requiredPermission)
    {
        return requiredPermission switch
        {
            "CanAccessAdminPanel" => permissions.CanAccessAdminPanel,
            "CanManageUsers" => permissions.CanManageUsers,
            _ => false
        };
    }
}
