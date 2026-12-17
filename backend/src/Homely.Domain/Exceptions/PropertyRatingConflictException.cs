namespace Homely.Domain.Exceptions;

public sealed class PropertyRatingConflictException(Exception innerException)
    : Exception("A rating already exists for this tenant and property.", innerException)
{
}
