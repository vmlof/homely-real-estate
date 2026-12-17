using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Common.DTOs;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.GetResidences;

public sealed class GetResidencesHandler : IRequestHandler<GetResidencesQuery,
    Result<List<ResidenceResponse>>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly ICurrentUser _currentUser;
    private readonly ILeaseRepository _leaseRepository;
    private readonly TimeProvider _timeProvider;

    public GetResidencesHandler(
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

    public async Task<Result<List<ResidenceResponse>>> Handle(GetResidencesQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result<List<ResidenceResponse>>.Failure(UserErrors.Unauthorized);

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);

        var leases = await _leaseRepository.GetByTenantUserAsync(
            _currentUser.UserId, cancellationToken);

        return Result<List<ResidenceResponse>>.Success(leases.ToResidencesResponse(today, _storageService));
    }
}