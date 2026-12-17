using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Alerts.GetAll;

public sealed class GetAlertsHandler : IRequestHandler<GetAlertsQuery, Result<List<GetAlertResponse>>>
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IAlertRepository _alertRepository;

    public GetAlertsHandler(
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        IAlertRepository alertRepository)
    {
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _alertRepository = alertRepository;
    }

    public async Task<Result<List<GetAlertResponse>>> Handle(GetAlertsQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result<List<GetAlertResponse>>.Failure(UserErrors.Unauthorized);

        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result<List<GetAlertResponse>>.Failure(UserErrors.ProfileNotFound);

        var alerts = await _alertRepository.GetAllAsync(tenant.Id, cancellationToken);
        var response = alerts.ToGetAlertsResponse();

        return Result<List<GetAlertResponse>>.Success(response);
    }
}