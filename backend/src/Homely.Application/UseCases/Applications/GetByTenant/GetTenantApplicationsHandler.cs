using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Applications.GetByTenant;

public sealed class GetTenantApplicationsHandler
    : IRequestHandler<GetTenantApplicationsQuery, Result<List<TenantApplicationResponse>>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly ICurrentUser _currentUser;
    private readonly IRentalApplicationRepository _applicationRepository;

    public GetTenantApplicationsHandler(
        IPropertyPhotoUrlProvider storageService,
        ICurrentUser currentUser,
        IRentalApplicationRepository applicationRepository)
    {
        _storageService = storageService;
        _currentUser = currentUser;
        _applicationRepository = applicationRepository;
    }

    public async Task<Result<List<TenantApplicationResponse>>> Handle(
        GetTenantApplicationsQuery request,
        CancellationToken cancellationToken)
    {
        var applications = await _applicationRepository
            .GetByTenantUserIdAsync(_currentUser.UserId, cancellationToken);

        var response = applications.ToTenantApplicationsResponse(_storageService);

        return Result<List<TenantApplicationResponse>>.Success(response);
    }
}
