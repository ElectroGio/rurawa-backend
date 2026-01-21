namespace Application.Abstractions.Identity;

public interface IApplicationUser
{
    Guid Id { get; }
    string? Email { get; }
    string? PhoneNumber { get; }
    Guid? DomainUserId { get; }
    bool IsPhoneVerified { get; }
}
