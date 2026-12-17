using Homely.Application.Common.DTOs;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Repositories;
using MediatR;
using Homely.Application.Abstractions;

namespace Homely.Application.UseCases.Leases.GetByProperty;

public sealed class GetLeasesByPropertyHandler : IRequestHandler<GetLeasesByPropertyQuery,
    Result<List<LeaseOverview>>>
{
    private readonly ILeaseRepository _leaseRepository;
    private readonly ICurrentUser _currentUser;

    public GetLeasesByPropertyHandler(ILeaseRepository leaseRepository, ICurrentUser currentUser)
    {
        _leaseRepository = leaseRepository;
        _currentUser = currentUser;
    }

    public async Task<Result<List<LeaseOverview>>> Handle(GetLeasesByPropertyQuery request,
        CancellationToken cancellationToken)
    {
        var leases = await _leaseRepository.GetByPropertyAsync(
            request.Id, _currentUser.UserId, cancellationToken);

        return Result<List<LeaseOverview>>.Success(leases.ToLeaseOverview());
    }
}