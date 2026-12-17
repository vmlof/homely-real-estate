using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Applications.GetByManager;

public sealed class GetManagerApplicationsHandler : IRequestHandler<GetManagerApplicationsQuery,
    Result<List<ManagerApplicationResponse>>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly ICurrentUser _currentUser;
    private readonly IRentalApplicationRepository _applicationRepository;

    public GetManagerApplicationsHandler(
        IPropertyPhotoUrlProvider storageService,
        ICurrentUser currentUser,
        IRentalApplicationRepository applicationRepository)
    {
        _storageService = storageService;
        _currentUser = currentUser;
        _applicationRepository = applicationRepository;
    }

    public async Task<Result<List<ManagerApplicationResponse>>> Handle(
        GetManagerApplicationsQuery request,
        CancellationToken cancellationToken)
    {
        var applications = await _applicationRepository
            .GetByManagerIdAsync(_currentUser.UserId, cancellationToken);

        var response = applications.ToManagerApplicationsResponse(_storageService);

        return Result<List<ManagerApplicationResponse>>.Success(response);
    }
}
