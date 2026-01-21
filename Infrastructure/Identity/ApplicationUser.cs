using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public Guid? DomainUserId { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public string? PhoneVerificationCode { get; set; }
    public DateTime? PhoneVerificationCodeExpiry { get; set; }
    public bool IsPhoneVerified { get; set; }
}
