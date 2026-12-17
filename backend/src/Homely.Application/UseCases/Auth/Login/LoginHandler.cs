using Homely.Application.Abstractions.Authentication;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Auth.Login;

public sealed class LoginHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenProvider _tokenProvider;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly RefreshSessionLifetime _refreshLifetime;
    private readonly TimeProvider _timeProvider;

    public LoginHandler(
        IUnitOfWork unitOfWork,
        IUserRepository userRepository,
        ISessionRepository sessionRepository,
        ITokenProvider tokenProvider,
        IPasswordHasher passwordHasher,
        RefreshSessionLifetime refreshLifetime,
        TimeProvider timeProvider)
    {
        _unitOfWork = unitOfWork;
        _tokenProvider = tokenProvider;
        _passwordHasher = passwordHasher;
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _refreshLifetime = refreshLifetime;
        _timeProvider = timeProvider;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Result<LoginResponse>.Failure(LoginErrors.InvalidCredentials);

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<LoginResponse>.Failure(LoginErrors.InvalidCredentials);
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var rawRefreshToken = _tokenProvider.GenerateRefreshToken();
        var tokenHash = RefreshTokenHasher.Hash(rawRefreshToken);

        var session = Session.Start(
            user.Id,
            tokenHash,
            now,
            now.AddDays(_refreshLifetime.Days));

        await _sessionRepository.AddAsync(session, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result<LoginResponse>.Success(
            new LoginResponse(_tokenProvider.GenerateAccessToken(user), rawRefreshToken));
    }
}
