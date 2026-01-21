namespace Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<(bool Succeeded, string[] Errors, Guid? UserId)> CreateUserAsync(
        string email,
        string password,
        string phoneNumber,
        Guid? domainUserId = null);

    Task<IApplicationUser?> FindByEmailAsync(string email);
    
    Task<IApplicationUser?> FindByIdAsync(Guid userId);
    
    Task<(bool Succeeded, string[] Errors)> CheckPasswordAsync(IApplicationUser user, string password);
    
    Task<List<string>> GetRolesAsync(IApplicationUser user);
    
    Task<(bool Succeeded, string[] Errors)> AddToRoleAsync(IApplicationUser user, string role);
    
    Task<(bool Succeeded, string[] Errors)> UpdateUserAsync(IApplicationUser user, 
        Action<IApplicationUser> updateAction);
    
    Task<string> GeneratePasswordResetTokenAsync(IApplicationUser user);
    
    Task<(bool Succeeded, string[] Errors)> ResetPasswordAsync(IApplicationUser user, string token, string newPassword);
}
