using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Users.GetProfile;

public sealed class GetUserProfileHandler : IRequestHandler<GetUserProfileQuery, Result<UserProfileResponse>>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IManagerRepository _managerRepository;
    private readonly ITenantRepository _tenantRepository;


    public GetUserProfileHandler(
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

    public async Task<Result<UserProfileResponse>> Handle(GetUserProfileQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(_currentUser.UserId, cancellationToken);

        if (user is null)
            return Result<UserProfileResponse>.Failure(UserErrors.UserNotFound);

        var name = user.Role switch
        {
            Role.Manager => (await _managerRepository.GetUserByIdAsync(
                user.Id, cancellationToken))?.Name,
            Role.Tenant => (await _tenantRepository.GetUserByIdAsync(
                user.Id, cancellationToken))?.Name,
            _ => null
        };

        if (name is null)
            return Result<UserProfileResponse>.Failure(UserErrors.ProfileNotFound);

        return Result<UserProfileResponse>.Success(
            new UserProfileResponse(user.Id, name, user.Email, user.Role));
    }
}