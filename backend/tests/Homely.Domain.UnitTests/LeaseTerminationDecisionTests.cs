using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class LeaseTerminationDecisionTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 1, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ApprovesAReplacementDateAndPreservesTheFirstDecisionOnRetry()
    {
        var (lease, request) = CreatePending(Today.AddDays(10));
        var decisionAt = Now.ToOffset(TimeSpan.FromHours(-3));

        Assert.True(request.Approve(lease, Today, decisionAt).Value);
        Assert.Equal(LeaseTerminationRequestStatus.Approved, request.Status);
        Assert.Equal(Today, request.ApprovedEndDate);
        Assert.Equal(Today.AddDays(-1), request.RequestedEndDate);
        Assert.Equal(Today.AddDays(10), request.LeaseEndDateAtSubmission);
        Assert.Equal(Today, lease.EndDate);
        Assert.Equal(LeaseStatus.Active, lease.GetStatusOn(Today));
        Assert.Equal(LeaseStatus.Ended, lease.GetStatusOn(Today.AddDays(1)));
        Assert.Equal(Now, request.DecidedAt);
        Assert.Equal(TimeSpan.Zero, request.DecidedAt!.Value.Offset);

        Assert.False(request.Approve(lease, Today, Now.AddDays(1)).Value);
        Assert.Equal(Now, request.DecidedAt);
        Assert.Equal(LeaseTerminationRequestErrors.AlreadyDecided,
            request.Approve(lease, Today.AddDays(1), Now).Error);
        Assert.Equal(LeaseTerminationRequestErrors.AlreadyDecided, request.Deny(Now).Error);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10)]
    [InlineData(11)]
    public void RejectsDatesOutsideTodayThroughTheDayBeforeLeaseEnd(int offset)
    {
        var originalEnd = Today.AddDays(10);
        var (lease, request) = CreatePending(originalEnd);

        var result = request.Approve(lease, Today.AddDays(offset), Now);

        Assert.Equal(LeaseTerminationRequestErrors.InvalidEndDate, result.Error);
        Assert.Equal(LeaseTerminationRequestStatus.Pending, request.Status);
        Assert.Null(request.DecidedAt);
        Assert.Equal(originalEnd, lease.EndDate);
    }

    [Fact]
    public void AllowsDenialAfterExpiryAndRejectsApproval()
    {
        var originalEnd = Today.AddDays(-1);
        var (lease, request) = CreatePending(originalEnd, Today.AddDays(-2));

        Assert.Equal(LeaseTerminationRequestErrors.LeaseNotActive, request.Approve(lease, Today, Now).Error);
        Assert.True(request.Deny(Now).Value);
        Assert.False(request.Deny(Now.AddDays(1)).Value);
        Assert.Equal(LeaseTerminationRequestStatus.Denied, request.Status);
        Assert.Equal(Now, request.DecidedAt);
        Assert.Null(request.ApprovedEndDate);
        Assert.Equal(originalEnd, lease.EndDate);
        Assert.Equal(LeaseTerminationRequestErrors.AlreadyDecided, request.Approve(lease, Today, Now).Error);
    }

    [Fact]
    public void RejectsDecisionsBeforeSubmission()
    {
        var (lease, request) = CreatePending(Today.AddDays(10));
        var beforeSubmission = request.SubmittedAt.AddTicks(-1);

        Assert.Equal(LeaseTerminationRequestErrors.InvalidDecisionTime, request.Deny(beforeSubmission).Error);
        Assert.Equal(LeaseTerminationRequestErrors.InvalidDecisionTime,
            request.Approve(lease, Today, beforeSubmission).Error);
        Assert.Equal(LeaseTerminationRequestStatus.Pending, request.Status);
    }

    private static (Lease, LeaseTerminationRequest) CreatePending(
        DateOnly leaseEndDate, DateOnly? requestedEndDate = null)
    {
        var lease = Lease.Create(1, 3, Today.AddDays(-5), leaseEndDate, 1500m, 0m).Value;
        typeof(Lease).GetProperty(nameof(Lease.Id))!.SetValue(lease, 7);
        var request = LeaseTerminationRequest.Create(
            lease, requestedEndDate ?? Today.AddDays(-1), null, Now.AddDays(-3), false).Value;
        return (lease, request);
    }
}
