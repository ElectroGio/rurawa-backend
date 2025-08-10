using Domain.Exceptions.Base;

namespace Domain.Exceptions;

public sealed class RoleNotFoundException : NotFoundException
{
    public RoleNotFoundException(Guid roleId) :
        base($"The role with the identifier {roleId} was not found.")
    {
    }
}