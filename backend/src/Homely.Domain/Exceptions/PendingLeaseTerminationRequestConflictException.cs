namespace Homely.Domain.Exceptions;

public sealed class PendingLeaseTerminationRequestConflictException(Exception innerException)
    : Exception("A pending termination request already exists for this lease.", innerException)
{
}
