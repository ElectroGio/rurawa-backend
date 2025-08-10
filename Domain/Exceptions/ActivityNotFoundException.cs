using Domain.Exceptions.Base;

namespace Domain.Exceptions;

public class ActivityNotFoundException: NotFoundException
{
    public ActivityNotFoundException(Guid userId) : base($"The activity with the identifier {userId} was not found.")
    {
    }
}