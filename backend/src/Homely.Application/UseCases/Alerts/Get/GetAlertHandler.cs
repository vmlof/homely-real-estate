using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Alerts.Get;

public sealed class GetAlertHandler : IRequestHandler<GetAlertQuery, Result<GetAlertResponse>>
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IAlertRepository _alertRepository;

    public GetAlertHandler(
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        IAlertRepository alertRepository)
    {
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _alertRepository = alertRepository;
    }

    public async Task<Result<GetAlertResponse>> Handle(GetAlertQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result<GetAlertResponse>.Failure(UserErrors.Unauthorized);

        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result<GetAlertResponse>.Failure(UserErrors.ProfileNotFound);

        var alert = await _alertRepository.GetByIdAsync(request.Id, tenant.Id, cancellationToken);
        if (alert is null)
            return Result<GetAlertResponse>.Failure(AlertErrors.NotFound);

        return Result<GetAlertResponse>.Success(alert.ToGetAlertResponse());
    }
}
