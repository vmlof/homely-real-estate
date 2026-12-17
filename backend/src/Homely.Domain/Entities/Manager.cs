using Homely.Domain.Common;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed class Manager : Entity<int>
{
    private Manager()
    {
    }

    private Manager(int userId, string name, string phoneNumber)
    {
        UserId = userId;
        Name = name;
        PhoneNumber = phoneNumber;
    }

    public string Name { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public int UserId { get; private set; }
    public User User { get; private set; } = null!;
    public DateTimeOffset? LastDailyReportAtUtc { get; private set; }
    public Guid? DailyReportReservationId { get; private set; }
    public DateTimeOffset? DailyReportReservedUntilUtc { get; private set; }

    public Result<Guid> ReserveDailyReport(DateTimeOffset now, DateTimeOffset scheduledAt, TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero || scheduledAt > now)
            return Result<Guid>.Failure(PropertyErrors.InvalidMonitoringSchedule);

        if (LastDailyReportAtUtc >= scheduledAt || DailyReportReservedUntilUtc > now)
            return Result<Guid>.Failure(PropertyErrors.MonitoringNotDue);

        DailyReportReservationId = Guid.NewGuid();
        DailyReportReservedUntilUtc = now.Add(duration);

        return Result<Guid>.Success(DailyReportReservationId.Value);
    }

    public Result ConfirmDailyReport(Guid reservationId, DateTimeOffset now)
    {
        if (DailyReportReservationId != reservationId || DailyReportReservedUntilUtc <= now ||
            DailyReportReservedUntilUtc is null)
            return Result.Failure(PropertyErrors.MonitoringReservationLost);

        LastDailyReportAtUtc = now.ToUniversalTime();
        DailyReportReservationId = null;
        DailyReportReservedUntilUtc = null;

        return Result.Success();
    }

    private readonly List<Property> _properties = [];
    public IReadOnlyCollection<Property> Properties => _properties.AsReadOnly();

    public static Result<Manager> Create(int userId, string name, string phoneNumber)
    {
        if (userId <= 0)
            return Result<Manager>.Failure(ManagerErrors.InvalidUserId);

        if (string.IsNullOrEmpty(name))
            return Result<Manager>.Failure(ManagerErrors.EmptyName);

        if (string.IsNullOrEmpty(phoneNumber))
            return Result<Manager>.Failure(ManagerErrors.EmptyPhoneNumber);

        var manager = new Manager(userId, name, phoneNumber);
        return Result<Manager>.Success(manager);
    }

    public Result Update(string? name, string? phoneNumber)
    {
        if (string.IsNullOrEmpty(name))
            return Result.Failure(ManagerErrors.EmptyName);

        if (string.IsNullOrEmpty(phoneNumber))
            return Result.Failure(ManagerErrors.EmptyPhoneNumber);

        Name = name;
        PhoneNumber = phoneNumber;
        return Result.Success();
    }
}