using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Alerts.Add;

public sealed class AddAlertHandler : IRequestHandler<AddAlertCommand, Result<GetAlertResponse>>
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IAlertRepository _alertRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddAlertHandler(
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

    public async Task<Result<GetAlertResponse>> Handle(AddAlertCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result<GetAlertResponse>.Failure(UserErrors.Unauthorized);

        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result<GetAlertResponse>.Failure(UserErrors.ProfileNotFound);

        var newAlert = Alert.Create(
            tenant.Id, request.City, request.MaxMonthlyRent,
            request.MinimumBedRooms, request.IsPetAllowed,
            request.IsParkingIncluded, request.Frequency, _currentUser.Email);

        if (newAlert.IsFailure)
            return Result<GetAlertResponse>.Failure(newAlert.Error);

        await _alertRepository.AddAsync(newAlert.Value, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);


        var response = newAlert.Value.ToGetAlertResponse();
        return Result<GetAlertResponse>.Success(response);
    }
}
