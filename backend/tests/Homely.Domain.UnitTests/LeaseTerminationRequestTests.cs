using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class LeaseTerminationRequestTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);
    private static readonly DateTimeOffset SubmittedAt = new(2026, 12, 13, 22, 0, 0, TimeSpan.FromHours(-3));

    [Theory]
    [InlineData("  Move-out plans  ", "Move-out plans")]
    [InlineData("  ", null)]
    [InlineData(null, null)]
    public void CreatesPendingRequestWithoutChangingLease(string? message, string? expected)
    {
        var lease = CreateLease(-1, 10);

        var result = LeaseTerminationRequest.Create(lease, Today, message, SubmittedAt, false);

        Assert.True(result.IsSuccess);
        var request = result.Value;
        Assert.Equal(lease.Id, request.LeaseId);
        Assert.Equal(Today, request.RequestedEndDate);
        Assert.Equal(Today.AddDays(10), request.LeaseEndDateAtSubmission);
        Assert.Equal(Today.AddDays(10), lease.EndDate);
        Assert.Equal(expected, request.Message);
        Assert.Equal(SubmittedAt.UtcDateTime, request.SubmittedAt.UtcDateTime);
        Assert.Equal(TimeSpan.Zero, request.SubmittedAt.Offset);
        Assert.Equal(LeaseTerminationRequestStatus.Pending, request.Status);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10)]
    [InlineData(11)]
    public void RejectsDatesBeforeTodayOrOnOrAfterTheCurrentEnd(int offset)
    {
        var result = LeaseTerminationRequest.Create(
            CreateLease(-1, 10), Today.AddDays(offset), null, SubmittedAt, false);

        Assert.Equal(LeaseTerminationRequestErrors.InvalidEndDate, result.Error);
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(-10, -1)]
    public void RejectsInactiveLeases(int startOffset, int endOffset)
    {
        var result = LeaseTerminationRequest.Create(
            CreateLease(startOffset, endOffset), Today, null, SubmittedAt, false);

        Assert.Equal(LeaseTerminationRequestErrors.LeaseNotActive, result.Error);
    }

    [Fact]
    public void EnforcesPendingRequestAndMessageRules()
    {
        var lease = CreateLease(0, 10);
        var maxLength = new string('x', LeaseTerminationRequest.MaxMessageLength);

        Assert.True(LeaseTerminationRequest.Create(lease, Today, maxLength, SubmittedAt, false).IsSuccess);
        Assert.Equal(LeaseTerminationRequestErrors.InvalidMessage,
            LeaseTerminationRequest.Create(lease, Today, maxLength + "x", SubmittedAt, false).Error);
        Assert.Equal(LeaseTerminationRequestErrors.AlreadyPending,
            LeaseTerminationRequest.Create(lease, Today, null, SubmittedAt, true).Error);
    }

    private static Lease CreateLease(int startOffset, int endOffset)
    {
        var lease = Lease.Create(1, 3, Today.AddDays(startOffset), Today.AddDays(endOffset), 1500m, 0m).Value;
        typeof(Lease).GetProperty(nameof(Lease.Id))!.SetValue(lease, 7);
        return lease;
    }
}
