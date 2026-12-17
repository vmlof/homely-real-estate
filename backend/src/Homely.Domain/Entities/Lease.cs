namespace Homely.Domain.Entities;

using Homely.Domain.Enums;
using Homely.Domain.Common;
using Homely.Domain.Errors;

public sealed class Lease : Entity<int>
{
    private Lease()
    {
    }

    private Lease(int propertyId, int tenantId, DateOnly startDate, DateOnly endDate,
        decimal rent, decimal deposit)
    {
        PropertyId = propertyId;
        TenantId = tenantId;
        StartDate = startDate;
        EndDate = endDate;
        Rent = rent;
        Deposit = deposit;
    }

    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal Rent { get; private set; }
    public decimal Deposit { get; private set; }
    public int PropertyId { get; private set; }
    public Property Property { get; private set; } = null!;
    public int TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;

    public static Result<Lease> Create(
        int propertyId, int tenantId, DateOnly start, DateOnly end,
        decimal rent, decimal deposit)
    {
        if (propertyId <= 0)
            return Result<Lease>.Failure(LeaseErrors.InvalidProperty);

        if (tenantId <= 0)
            return Result<Lease>.Failure(LeaseErrors.InvalidTenant);

        if (end < start)
            return Result<Lease>.Failure(LeaseErrors.InvalidDateRange);

        if (rent <= 0)
            return Result<Lease>.Failure(LeaseErrors.InvalidRent);

        if (deposit < 0)
            return Result<Lease>.Failure(LeaseErrors.InvalidDeposit);

        return Result<Lease>.Success(new Lease(
            propertyId, tenantId, start, end, rent, deposit));
    }

    internal Result ShortenTo(DateOnly endDate, DateOnly today)
    {
        if (!IsActiveOn(today))
            return Result.Failure(LeaseTerminationRequestErrors.LeaseNotActive);

        if (endDate < today || endDate >= EndDate)
            return Result.Failure(LeaseTerminationRequestErrors.InvalidEndDate);

        EndDate = endDate;
        return Result.Success();
    }

    public bool IsActiveOn(DateOnly date) => GetStatusOn(date) == LeaseStatus.Active;
    public DateOnly? GetLatestEarlyEndDate(DateOnly date)
    {
        return IsActiveOn(date) && date < EndDate ? EndDate.AddDays(-1) : null;
    }


    public bool HasStartedOn(DateOnly date) => StartDate <= date;

    public LeaseStatus GetStatusOn(DateOnly date)
    {
        if (date < StartDate)
            return LeaseStatus.Upcoming;

        if (date > EndDate)
            return LeaseStatus.Ended;

        return LeaseStatus.Active;
    }
}
