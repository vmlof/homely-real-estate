using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class LeaseErrors
{
    public static readonly Error OverlappingDates = new(
        "Lease.OverlappingDates", "This property already has a lease during the selected dates.", ErrorType.Conflict);

    public static readonly Error InvalidProperty = new(
        "Lease.InvalidProperty", "A valid property is required for a lease.", ErrorType.Validation);

    public static readonly Error InvalidTenant = new(
        "Lease.InvalidTenant", "A valid tenant is required for a lease.", ErrorType.Validation);

    public static readonly Error InvalidDateRange = new(
        "Lease.InvalidDateRange", "The lease end must be on or after its start.", ErrorType.Validation);

    public static readonly Error InvalidRent = new(
        "Lease.InvalidRent", "Rent must be greater than zero.", ErrorType.Validation);

    public static readonly Error InvalidDeposit = new(
        "Lease.InvalidDeposit", "The deposit cannot be negative.", ErrorType.Validation);
}
