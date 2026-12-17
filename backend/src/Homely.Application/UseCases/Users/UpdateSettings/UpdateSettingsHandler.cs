using FluentValidation;
using Homely.Application.Abstractions;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Users.UpdateSettings;

public sealed class UpdateSettingsHandler :
    IRequestHandler<UpdateSettingsCommand, Result<UpdateSettingsResponse>>
{
    private readonly IValidator<UpdateSettingsCommand> _validator;
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IManagerRepository _managerRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSettingsHandler(
        IValidator<UpdateSettingsCommand> validator,
        ICurrentUser currentUser,
        IUserRepository userRepository,
        IManagerRepository managerRepository,
        ITenantRepository tenantRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _validator = validator;
        _currentUser = currentUser;
        _userRepository = userRepository;
        _managerRepository = managerRepository;
        _tenantRepository = tenantRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<UpdateSettingsResponse>> Handle(UpdateSettingsCommand request,
        CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<UpdateSettingsResponse>.Failure(
                SettingsErrors.InvalidInput(validation.Errors[0].ErrorMessage));

        var user = await _userRepository.GetByIdToUpdateAsync(
            _currentUser.UserId, cancellationToken);

        if (user is null)
            return Result<UpdateSettingsResponse>.Failure(UserErrors.UserNotFound);

        var changedPassword = ChangePasswordIfRequested(user, request);
        if (changedPassword.IsFailure)
            return Result<UpdateSettingsResponse>.Failure(changedPassword.Error);

        var changedEmail = user.ChangeEmail(request.Email);
        if (changedEmail.IsFailure)
            return Result<UpdateSettingsResponse>.Failure(changedEmail.Error);

        var updatedData = user.Role switch
        {
            Role.Manager => await UpdateManagerAsync(user.Id, request, cancellationToken),
            Role.Tenant => await UpdateTenantAsync(user.Id, request, cancellationToken),
            _ => Result<UpdateSettingsResponse>.Failure(UserErrors.InvalidRole)
        };
        if (updatedData.IsFailure)
            return updatedData;

        await _unitOfWork.CommitAsync(cancellationToken);
        return updatedData;
    }

    private Result ChangePasswordIfRequested(User user, UpdateSettingsCommand request)
    {
        if (request.NewPassword is null)
            return Result.Success();

        return user.ChangePassword(request.CurrentPassword, request.NewPassword, _passwordHasher);
    }

    private async Task<Result<UpdateSettingsResponse>> UpdateManagerAsync(
        int userId, UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        var manager = await _managerRepository.GetUserByIdToUpdateAsync(userId, cancellationToken);
        if (manager is null)
            return Result<UpdateSettingsResponse>.Failure(UserErrors.ProfileNotFound);

        var updated = manager.Update(request.Name, request.PhoneNumber);
        if (updated.IsFailure)
            return Result<UpdateSettingsResponse>.Failure(updated.Error);

        return new UpdateSettingsResponse(manager.Name, request.Email!, manager.PhoneNumber);
    }

    private async Task<Result<UpdateSettingsResponse>> UpdateTenantAsync(
        int userId, UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetUserByIdToUpdateAsync(userId, cancellationToken);
        if (tenant is null)
            return Result<UpdateSettingsResponse>.Failure(UserErrors.ProfileNotFound);

        var updated = tenant.Update(request.Name, request.PhoneNumber);
        if (updated.IsFailure)
            return Result<UpdateSettingsResponse>.Failure(updated.Error);

        return new UpdateSettingsResponse(tenant.Name, request.Email!, tenant.PhoneNumber);
    }
}
