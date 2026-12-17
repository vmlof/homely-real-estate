using Homely.Application.Common.DTOs;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Domain.Common;
using Homely.Domain.Repositories;
using MediatR;
using Homely.Application.Abstractions;

namespace Homely.Application.UseCases.Leases.GetByUser;

public sealed class GetLeasesByUserHandler :
    IRequestHandler<GetLeasesByUserQuery, Result<List<LeaseResponse>>>
{
    private readonly ICurrentUser _currentUser;
    private readonly ILeaseRepository _leaseRepository;

    public GetLeasesByUserHandler(ICurrentUser currentUser, ILeaseRepository leaseRepository)
    {
        _currentUser = currentUser;
        _leaseRepository = leaseRepository;
    }

    public async Task<Result<List<LeaseResponse>>> Handle(GetLeasesByUserQuery request,
        CancellationToken cancellationToken)
    {
        var leases = await _leaseRepository.GetByUserAsync(
            request.Id, _currentUser.UserId, cancellationToken);

        return Result<List<LeaseResponse>>.Success(leases.ToLeaseResponse());
    }
}