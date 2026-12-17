using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed class Alert : Entity<int>
{
    private Alert()
    {
    }

    private Alert(
        int tenantId,
        string city,
        decimal maxMonthlyRent,
        int minimumBedRooms,
        bool isPetAllowed,
        bool isParkingIncluded,
        AlertFrequency frequency,
        string email)
    {
        TenantId = tenantId;
        City = city;
        MaxMonthlyRent = maxMonthlyRent;
        MinimumBedRooms = minimumBedRooms;
        IsPetAllowed = isPetAllowed;
        IsParkingIncluded = isParkingIncluded;
        Frequency = frequency;
        Email = email;
        IsActive = true;
    }

    public int TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public string City { get; private set; } = string.Empty;
    public decimal MaxMonthlyRent { get; private set; }
    public int MinimumBedRooms { get; private set; }
    public bool IsPetAllowed { get; private set; }
    public bool IsParkingIncluded { get; private set; }
    public AlertFrequency Frequency { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime? LastTriggeredAt { get; private set; }
    public Guid? DeliveryReservationId { get; private set; }
    public DateTime? DeliveryReservedUntilUtc { get; private set; }

    public static Result<Alert> Create(
        int tenantId,
        string city,
        decimal maxMonthlyRent,
        int minimumBedRooms,
        bool isPetAllowed,
        bool isParkingIncluded,
        AlertFrequency frequency,
        string email)
    {
        if (tenantId <= 0)
            return Result<Alert>.Failure(AlertErrors.InvalidTenantId);

        if (string.IsNullOrWhiteSpace(city))
            return Result<Alert>.Failure(AlertErrors.EmptyCity);

        if (maxMonthlyRent <= 0)
            return Result<Alert>.Failure(AlertErrors.InvalidMaxMonthlyRent);

        if (minimumBedRooms <= 0)
            return Result<Alert>.Failure(AlertErrors.InvalidMinimumBedrooms);

        if (string.IsNullOrEmpty(email))
            return Result<Alert>.Failure(AlertErrors.EmptyEmail);

        if (!Enum.IsDefined(frequency))
            return Result<Alert>.Failure(AlertErrors.InvalidFrequency);

        var alert = new Alert(tenantId, city, maxMonthlyRent, minimumBedRooms,
            isPetAllowed, isParkingIncluded, frequency, email);

        return Result<Alert>.Success(alert);
    }

    public Result Update(
        int tenantId,
        string city,
        decimal maxMonthlyRent,
        int minimumBedRooms,
        bool isPetAllowed,
        bool isParkingIncluded,
        AlertFrequency frequency,
        string userEmail)
    {
        if (tenantId <= 0)
            return Result.Failure(AlertErrors.InvalidTenantId);

        if (string.IsNullOrWhiteSpace(city))
            return Result.Failure(AlertErrors.EmptyCity);

        if (maxMonthlyRent <= 0)
            return Result.Failure(AlertErrors.InvalidMaxMonthlyRent);

        if (minimumBedRooms <= 0)
            return Result.Failure(AlertErrors.InvalidMinimumBedrooms);

        if (string.IsNullOrEmpty(userEmail) ||
            !string.Equals(userEmail, Email, StringComparison.OrdinalIgnoreCase))
            return Result.Failure(AlertErrors.InvalidEmail);

        if (!Enum.IsDefined(frequency))
            return Result.Failure(AlertErrors.InvalidFrequency);

        City = city;
        MaxMonthlyRent = maxMonthlyRent;
        MinimumBedRooms = minimumBedRooms;
        IsPetAllowed = isPetAllowed;
        IsParkingIncluded = isParkingIncluded;
        Frequency = frequency;

        return Result.Success();
    }

    public bool IsDue(DateTime nowUtc) =>
        IsActive &&
        (DeliveryReservedUntilUtc is null || DeliveryReservedUntilUtc <= nowUtc) &&
        (Frequency switch
        {
            AlertFrequency.Instant => true,
            AlertFrequency.Daily => LastTriggeredAt is null || LastTriggeredAt <= nowUtc.AddDays(-1),
            AlertFrequency.Weekly => LastTriggeredAt is null || LastTriggeredAt <= nowUtc.AddDays(-7),
            _ => false
        });

    public void MarkAsTriggered(DateTime triggeredAt)
    {
        LastTriggeredAt = triggeredAt;
        DeliveryReservationId = null;
        DeliveryReservedUntilUtc = null;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public Result UpdatePreferences(AlertFrequency? frequency, bool? isActive)
    {
        if (frequency is null && isActive is null)
            return Result.Failure(AlertErrors.EmptyPreferences);

        if (frequency is not null && !Enum.IsDefined(frequency.Value))
            return Result.Failure(AlertErrors.InvalidFrequency);

        Frequency = frequency ?? Frequency;
        IsActive = isActive ?? IsActive;
        return Result.Success();
    }
}
