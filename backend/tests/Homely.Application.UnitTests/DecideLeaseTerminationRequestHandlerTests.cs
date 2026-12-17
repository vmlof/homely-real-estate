using Homely.Application.Abstractions;
using Homely.Application.UseCases.Leases.DecideTerminationRequest;
using Homely.Application.UseCases.Leases.GetManagerTermination;
using Homely.Domain.Abstractions;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class DecideLeaseTerminationRequestHandlerTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 1, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CommitsTheDecisionOnceAndAcceptsAnIdenticalRetry(bool approve)
    {
        var request = CreatePending();
        var work = new Work();
        var notifier = new RecordingRealtimeNotifier(() => Assert.Equal(1, work.Commits));
        var handler = CreateHandler(request, work, notifier);
        var command = new DecideLeaseTerminationRequestCommand(7, approve ? Today : null);

        Assert.True((await handler.Handle(command, default)).IsSuccess);
        Assert.True((await handler.Handle(command, default)).IsSuccess);
        Assert.Equal(1, work.Commits);
        var sent = Assert.Single(notifier.Calls);
        Assert.Equal(23, sent.UserId);
        Assert.Equal(4, sent.Notification.ReferenceId);
        Assert.Equal(approve ? "lease.termination.approved" : "lease.termination.denied", sent.Notification.Type);
        Assert.Equal(Now, request.DecidedAt);
        Assert.Equal(approve ? LeaseTerminationRequestStatus.Approved : LeaseTerminationRequestStatus.Denied,
            request.Status);
        Assert.Equal(approve ? Today : Today.AddDays(10), request.Lease.EndDate);
    }

    [Fact]
    public async Task ReturnsNotFoundForARequestUnavailableToTheManager()
    {
        var work = new Work();
        var result = await CreateHandler(null, work).Handle(new(7, null), default);

        Assert.Equal(LeaseTerminationRequestErrors.NotFound, result.Error);
        Assert.Equal(0, work.Commits);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10)]
    public async Task RejectsInvalidApprovalDatesUsingTheInjectedClock(int offset)
    {
        var work = new Work();
        var request = CreatePending();
        var result = await CreateHandler(request, work).Handle(new(7, Today.AddDays(offset)), default);

        Assert.Equal(LeaseTerminationRequestErrors.InvalidEndDate, result.Error);
        Assert.Equal(0, work.Commits);
        Assert.Equal(LeaseTerminationRequestStatus.Pending, request.Status);
    }

    [Fact]
    public async Task TranslatesAConcurrentDecisionToAConflict()
    {
        var work = new Work(new ConcurrencyException("Concurrent decision.", new InvalidOperationException()));
        var result = await CreateHandler(CreatePending(), work).Handle(new(7, Today), default);

        Assert.Equal(LeaseTerminationRequestErrors.DecisionConflict, result.Error);
        Assert.Equal(1, work.Commits);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(10)]
    public async Task QueueOnlyOffersApprovalWhenLeaseCanBeShortened(int endOffset)
    {
        var request = CreatePending(endOffset);
        var handler = new GetManagerTerminationRequestsHandler(new CurrentUser(), new Requests(request), new FixedClock());
        var result = await handler.Handle(new(), default);

        var row = Assert.Single(result.Value);
        Assert.Equal("Pending", row.Request.Status);
        Assert.Equal("Garden Apartment", row.PropertyName);
        Assert.Equal("Tenant", row.TenantName);
        Assert.Equal(endOffset > 0, row.ApprovalWindow is not null);
    }

    private static DecideLeaseTerminationRequestHandler CreateHandler(
        LeaseTerminationRequest? request, Work work, RecordingRealtimeNotifier? notifier = null) =>
        new(new CurrentUser(), new Requests(request), work, new FixedClock(),
            notifier ?? new RecordingRealtimeNotifier(() => throw new InvalidOperationException("Unexpected notification.")));

    private static LeaseTerminationRequest CreatePending(int endOffset = 10)
    {
        var lease = TerminationTestLease.Create(4, Today.AddDays(-3), Today.AddDays(endOffset));
        var request = LeaseTerminationRequest.Create(lease, Today.AddDays(-2), null, Now.AddDays(-2), false).Value;
        typeof(LeaseTerminationRequest).GetProperty(nameof(LeaseTerminationRequest.Lease))!.SetValue(request, lease);
        return request;
    }

    private sealed class CurrentUser : ICurrentUser
    {
        public int UserId => 12;
        public string Email => "manager@example.test";
        public bool IsAuthenticated => true;
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class Work(Exception? failure = null) : IUnitOfWork
    {
        public int Commits { get; private set; }

        public Task CommitAsync(CancellationToken cancellationToken)
        {
            Commits++;
            return failure is null ? Task.CompletedTask : Task.FromException(failure);
        }
    }

    private sealed class Requests(LeaseTerminationRequest? request) : ILeaseTerminationRequestRepository
    {
        public Task<LeaseTerminationRequest?> GetByIdForManagerDecisionAsync(
            int requestId, int managerUserId, CancellationToken cancellationToken)
        {
            Assert.Equal(7, requestId);
            Assert.Equal(12, managerUserId);
            return Task.FromResult(request);
        }

        public Task<bool> HasPendingAsync(int leaseId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public void Add(LeaseTerminationRequest request) => throw new NotSupportedException();

        public Task<IReadOnlyList<LeaseTerminationRequest>> GetByLeaseForTenantAsync(
            int leaseId, int tenantUserId, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        public Task<IReadOnlyList<LeaseTerminationRequest>> GetByManagerUserAsync(
            int managerUserId, CancellationToken cancellationToken)
        {
            Assert.Equal(12, managerUserId);
            return Task.FromResult<IReadOnlyList<LeaseTerminationRequest>>(request is null ? [] : [request]);
        }
    }
}
