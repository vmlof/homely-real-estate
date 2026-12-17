using Homely.Application.Abstractions;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Alerts.UpdatePreferences;

public sealed class UpdateAlertPreferencesHandler : IRequestHandler<UpdateAlertPreferencesCommand, Result>
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IAlertRepository _alertRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAlertPreferencesHandler(
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        IAlertRepository alertRepository,
        IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _alertRepository = alertRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateAlertPreferencesCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result.Failure(UserErrors.ProfileNotFound);

        var alert = await _alertRepository.GetToUpdateByIdAsync(request.Id, tenant.Id, cancellationToken);
        if (alert is null)
            return Result.Failure(AlertErrors.NotFound);

        var result = alert.UpdatePreferences(request.Frequency, request.IsActive);
        if (result.IsFailure)
            return result;

        try
        {
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(AlertErrors.ConcurrentChange);
        }
    }
}