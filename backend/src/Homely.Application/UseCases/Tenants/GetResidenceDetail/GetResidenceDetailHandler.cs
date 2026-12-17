using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.GetResidenceDetail;

public sealed class GetResidenceDetailHandler : IRequestHandler<GetResidenceDetailQuery,
    Result<ResidenceDetail>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly ICurrentUser _currentUser;
    private readonly ILeaseRepository _leaseRepository;
    private readonly TimeProvider _timeProvider;

    public GetResidenceDetailHandler(
        IPropertyPhotoUrlProvider storageService,
        ICurrentUser currentUser,
        ILeaseRepository leaseRepository,
        TimeProvider timeProvider)
    {
        _storageService = storageService;
        _currentUser = currentUser;
        _leaseRepository = leaseRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<ResidenceDetail>> Handle(GetResidenceDetailQuery request,
        CancellationToken cancellationToken)
    {
        var lease = await _leaseRepository.GetByIdForTenantUserAsync(
            request.LeaseId,
            _currentUser.UserId,
            cancellationToken);

        if (lease is null)
            return Result<ResidenceDetail>.Failure(ResidenceErrors.NotFound);

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);

        var canWriteReview = lease.HasStartedOn(today) || await _leaseRepository
            .HasStartedLeaseAsync(lease.TenantId, lease.PropertyId, today, cancellationToken);

        return Result<ResidenceDetail>.Success(
            lease.ToResidenceDetail(today, _storageService, canWriteReview));
    }
}
