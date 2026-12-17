namespace Homely.Domain.Exceptions;

public sealed class PendingApplicationConflictException(Exception innerException)
    : Exception("A pending application already exists for this tenant and property.", innerException)
{
}
