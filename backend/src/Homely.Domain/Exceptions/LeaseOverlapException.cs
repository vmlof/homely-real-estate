namespace Homely.Domain.Exceptions;

public sealed class LeaseOverlapException(Exception innerException)
    : Exception("The lease dates overlap another lease for the property.", innerException);
