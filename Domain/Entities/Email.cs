using Domain.Entities.Base;

namespace Domain.Entities;

public class Email : DomainObject
{
    public string EmailAddress { get; private set; }
    public bool IsPrimary { get; private set; }
    public bool IsVerified { get; private set; }

    public Guid UserId { get; private set; }
    public virtual User User { get; private set; }

    private Email()
    {
    }

    public Email(string emailAddress, Guid userId, bool isPrimary = false, bool isVerified = false)
    {
        EmailAddress = emailAddress;
        IsPrimary = isPrimary;
        IsVerified = isVerified;
        UserId = userId;
    }
}