using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Users.GetSettings;

public sealed class GetSettingsHandler : IRequestHandler<GetSettingsQuery, Result<GetSettingsResponse>>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IManagerRepository _managerRepository;
    private readonly ITenantRepository _tenantRepository;


    public GetSettingsHandler(
        ICurrentUser currentUser,
        IUserRepository userRepository,
        IManagerRepository managerRepository,
        ITenantRepository tenantRepository)
    {
        _currentUser = currentUser;
        _userRepository = userRepository;
        _managerRepository = managerRepository;
        _tenantRepository = tenantRepository;
    }

    public async Task<Result<GetSettingsResponse>> Handle(GetSettingsQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(_currentUser.UserId, cancellationToken);
        GetSettingsResponse data;

        if (user is null)
            return Result<GetSettingsResponse>.Failure(UserErrors.UserNotFound);

        switch (user.Role)
        {
            case Role.Manager:
                var manager = await _managerRepository.GetUserByIdAsync(user.Id, cancellationToken);

                if (manager is null)
                    return Result<GetSettingsResponse>.Failure(UserErrors.ProfileNotFound);

                data = new GetSettingsResponse(manager.Name, user.Email, manager.PhoneNumber);
                break;

            case Role.Tenant:
                var tenant = await _tenantRepository.GetUserByIdAsync(user.Id, cancellationToken);

                if (tenant is null)
                    return Result<GetSettingsResponse>.Failure(UserErrors.ProfileNotFound);

                data = new GetSettingsResponse(tenant.Name, user.Email, tenant.PhoneNumber);
                break;

            default:
                return Result<GetSettingsResponse>.Failure(UserErrors.InvalidRole);
        }

        return Result<GetSettingsResponse>.Success(data);
    }
}