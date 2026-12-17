using FluentValidation;
using Homely.Application.Abstractions.Authentication;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Auth.Register;

public sealed class RegisterHandler : IRequestHandler<RegisterCommand, Result>
{
    private readonly IValidator<RegisterCommand> _validator;
    private readonly IUserRepository _userRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IManagerRepository _managerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterHandler(
        IValidator<RegisterCommand> validator,
        IUserRepository userRepository,
        ITenantRepository tenantRepository,
        IManagerRepository managerRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _validator = validator;
        _userRepository = userRepository;
        _tenantRepository = tenantRepository;
        _managerRepository = managerRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result.Failure(RegisterErrors.InvalidInput);

        var userExists = await _userRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);

        if (userExists != null)
            return Result.Failure(RegisterErrors.EmailAlreadyInUse);

        var passwordHash = _passwordHasher.Hash(request.PassWord);

        var userCreated = User.Create(request.Email.Trim(), passwordHash, request.Role);

        if (userCreated.IsFailure)
            return Result.Failure(userCreated.Error);

        await _userRepository.AddAsync(userCreated.Value, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        switch (userCreated.Value.Role)
        {
            case Role.Manager:
                var managerCreated = Manager.Create(
                    userCreated.Value.Id, request.UserName, request.PhoneNumber.Trim());

                if (managerCreated.IsFailure)
                    return Result.Failure(managerCreated.Error);

                await _managerRepository.AddAsync(managerCreated.Value, cancellationToken);
                break;

            case Role.Tenant:
                var tenantCreated = Tenant.Create(
                    userCreated.Value.Id, request.UserName, request.PhoneNumber.Trim());

                if (tenantCreated.IsFailure)
                    return Result.Failure(tenantCreated.Error);

                await _tenantRepository.AddAsync(tenantCreated.Value, cancellationToken);
                break;

            default:
                return Result.Failure(UserErrors.InvalidRole);
        }

        await _unitOfWork.CommitAsync(cancellationToken);
        return Result.Success();
    }
}