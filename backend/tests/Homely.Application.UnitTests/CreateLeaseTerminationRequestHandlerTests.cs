using Homely.Application.Abstractions;
using Homely.Application.UseCases.Leases.CreateTerminationRequest;
using Homely.Application.UseCases.Leases.GetTenantTermination;
using Homely.Domain.Abstractions;
using Homely.Domain.Entities;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class CreateLeaseTerminationRequestHandlerTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WritesOnceAndMapsAConcurrentDuplicate(bool concurrentDuplicate)
    {
        var requests = new Requests();
        var work = new UnitOfWork(concurrentDuplicate);
        var notifier = new RecordingRealtimeNotifier(() => Assert.Equal(1, work.Commits));
        var handler = CreateHandler(CreateLease(), requests, work, notifier);

        var result = await handler.Handle(new(7, Today, null), default);

        Assert.Equal(1, work.Commits);
        var request = Assert.Single(requests.Added);
        Assert.Equal(Today, request.RequestedEndDate);
        if (concurrentDuplicate)
        {
            Assert.Equal(LeaseTerminationRequestErrors.AlreadyPending, result.Error);
            Assert.Empty(notifier.Calls);
        }
        else
        {
            Assert.True(result.IsSuccess);
            var sent = Assert.Single(notifier.Calls);
            Assert.Equal(22, sent.UserId);
            Assert.Equal("lease.termination.requested", sent.Notification.Type);
        }
    }

    [Fact]
    public async Task RejectsAnAlreadyPendingRequestWithoutWriting()
    {
        var requests = new Requests { HasPending = true };
        var work = new UnitOfWork();
        var handler = CreateHandler(CreateLease(), requests, work);

        var result = await handler.Handle(new(7, Today, null), default);

        Assert.Equal(LeaseTerminationRequestErrors.AlreadyPending, result.Error);
        Assert.Empty(requests.Added);
        Assert.Equal(0, work.Commits);
    }

    [Fact]
    public async Task RejectsALeaseUnavailableToThisTenant()
    {
        var requests = new Requests();
        var work = new UnitOfWork();
        var handler = CreateHandler(null, requests, work);

        var result = await handler.Handle(new(7, Today, null), default);

        Assert.Equal(LeaseTerminationRequestErrors.LeaseNotFound, result.Error);
        Assert.Empty(requests.Added);
        Assert.Equal(0, work.Commits);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10)]
    public async Task RejectsAnOutOfRangeDateUsingTheInjectedClock(int offset)
    {
        var requests = new Requests();
        var work = new UnitOfWork();
        var handler = CreateHandler(CreateLease(), requests, work);

        var result = await handler.Handle(new(7, Today.AddDays(offset), null), default);

        Assert.Equal(LeaseTerminationRequestErrors.InvalidEndDate, result.Error);
        Assert.Empty(requests.Added);
        Assert.Equal(0, work.Commits);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HistoryOffersARequestWindowOnlyWhenNoRequestIsPending(bool pending)
    {
        var lease = CreateLease();
        var store = new Requests();
        if (pending)
        {
            var submission = new FixedClock().GetUtcNow();
            store.Add(LeaseTerminationRequest.Create(lease, Today, null, submission, false).Value);
        }

        var handler = new GetTenantTerminationRequestsHandler(new CurrentUser(), new Leases(lease), store, new FixedClock());
        var result = await handler.Handle(new(7), default);

        Assert.Equal(pending ? 1 : 0, result.Value.History.Count);
        if (pending)
            Assert.Null(result.Value.RequestWindow);
        else
            Assert.Equal(Today.AddDays(9), result.Value.RequestWindow!.Max);
    }

    private static CreateLeaseTerminationRequestHandler CreateHandler(
        Lease? lease, Requests requests, UnitOfWork work, RecordingRealtimeNotifier? notifier = null) =>
        new(new CurrentUser(), new Leases(lease), requests,
            new CreateLeaseTerminationRequestValidator(), work, new FixedClock(),
            notifier ?? new RecordingRealtimeNotifier(() => throw new InvalidOperationException("Unexpected notification.")));

    private static Lease CreateLease()
    {
        return TerminationTestLease.Create(7, Today.AddDays(-1), Today.AddDays(10));
    }

    private sealed class CurrentUser : ICurrentUser
    {
        public int UserId => 12;
        public string Email => "tenant@example.test";
        public bool IsAuthenticated => true;
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 14, 1, 0, 0, TimeSpan.Zero);
    }

    private sealed class UnitOfWork(bool concurrentDuplicate = false) : IUnitOfWork
    {
        public int Commits { get; private set; }

        public Task CommitAsync(CancellationToken cancellationToken)
        {
            Commits++;
            return concurrentDuplicate
                ? Task.FromException(new PendingLeaseTerminationRequestConflictException(new InvalidOperationException()))
                : Task.CompletedTask;
        }
    }

    private sealed class Requests : ILeaseTerminationRequestRepository
    {
        public bool HasPending { get; init; }
        public List<LeaseTerminationRequest> Added { get; } = [];

        public Task<bool> HasPendingAsync(int leaseId, CancellationToken cancellationToken)
        {
            Assert.Equal(7, leaseId);
            return Task.FromResult(HasPending);
        }

        public void Add(LeaseTerminationRequest request)
        {
            Added.Add(request);
        }

        public Task<IReadOnlyList<LeaseTerminationRequest>> GetByLeaseForTenantAsync(
            int leaseId, int tenantUserId, CancellationToken cancellationToken)
        {
            Assert.Equal(7, leaseId);
            Assert.Equal(12, tenantUserId);
            return Task.FromResult<IReadOnlyList<LeaseTerminationRequest>>(Added);
        }

        public Task<IReadOnlyList<LeaseTerminationRequest>> GetByManagerUserAsync(
            int managerUserId, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        public Task<LeaseTerminationRequest?> GetByIdForManagerDecisionAsync(
            int requestId, int managerUserId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }

    private sealed class Leases(Lease? lease) : ILeaseRepository
    {
        public Task<Lease?> GetByIdForTenantUserAsync(
            int leaseId, int tenantUserId, CancellationToken cancellationToken)
        {
            Assert.Equal(7, leaseId);
            Assert.Equal(12, tenantUserId);
            return Task.FromResult(lease);
        }

        public Task<List<Lease>> GetByUserAsync(int id, int userId, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetByPropertyAsync(int id, int userId, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetByTenantUserAsync(int userId, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetActiveLeasesByTenantUserAsync(
            int userId, DateOnly date, int? leaseId, CancellationToken token) => throw new NotSupportedException();
        public Task<bool> HasOverlappingLeaseAsync(
            int propertyId, DateOnly startDate, DateOnly endDate, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<Lease?> GetStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<bool> HasStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetStartedLeasesForPropertyAsync(int propertyId, DateOnly date, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<ActiveLeaseTotals> GetManagerActiveLeaseTotalsAsync(
            int userId, DateOnly today, CancellationToken token) => throw new NotSupportedException();
        public Task<IReadOnlyList<LeaseEndDetails>> GetManagerLeaseEndDetailsAsync(
            int userId, DateOnly today, DateOnly through, CancellationToken token) => throw new NotSupportedException();
        public Task<IReadOnlyDictionary<int, DateOnly>> GetLatestReservedEndDatesAsync(
            int[] propertyIds, DateOnly today, CancellationToken token) => throw new NotSupportedException();
    }
}
