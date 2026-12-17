using Homely.Application.Abstractions.Authentication;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Auth.RefreshToken;

public sealed class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenProvider _tokenProvider;
    private readonly ISessionRepository _sessionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RefreshSessionLifetime _refreshLifetime;
    private readonly TimeProvider _timeProvider;

    public RefreshTokenHandler(
        IUserRepository userRepository,
        ITokenProvider tokenProvider,
        ISessionRepository sessionRepository,
        IUnitOfWork unitOfWork,
        RefreshSessionLifetime refreshLifetime,
        TimeProvider timeProvider)
    {
        _userRepository = userRepository;
        _tokenProvider = tokenProvider;
        _sessionRepository = sessionRepository;
        _unitOfWork = unitOfWork;
        _refreshLifetime = refreshLifetime;
        _timeProvider = timeProvider;
    }

    public async Task<Result<LoginResponse>> Handle(RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Result<LoginResponse>.Failure(RefreshTokenErrors.Invalid);

        var currentHash = RefreshTokenHasher.Hash(request.RefreshToken);
        var session = await _sessionRepository.GetByTokenHashAsync(currentHash, cancellationToken);

        if (session is null)
            return Result<LoginResponse>.Failure(RefreshTokenErrors.Invalid);

        var user = await _userRepository.GetByIdAsync(session.UserId, cancellationToken);
        if (user is null)
            return Result<LoginResponse>.Failure(RefreshTokenErrors.Invalid);

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var rawReplacement = _tokenProvider.GenerateRefreshToken();
        var replacementHash = RefreshTokenHasher.Hash(rawReplacement);

        const int maxAttempts = 3;

        for (var attempt = 1; session is not null; attempt++)
        {
            var rotationResult = session.TryRotate(
                currentHash,
                replacementHash,
                now,
                now.AddDays(_refreshLifetime.Days));

            if (rotationResult == RotationResult.InvalidOrExpired)
                break;

            try
            {
                await _unitOfWork.CommitAsync(cancellationToken);
            }
            catch (ConcurrencyException) when (rotationResult == RotationResult.Success)
            {
                break;
            }
            catch (ConcurrencyException) when (attempt < maxAttempts)
            {
                session = await _sessionRepository.ReloadByTokenHashAsync(
                    session, currentHash, cancellationToken);
                continue;
            }

            if (rotationResult == RotationResult.TokenReused)
                break;

            var accessToken = _tokenProvider.GenerateAccessToken(user);
            return Result<LoginResponse>.Success(new LoginResponse(accessToken, rawReplacement));
        }

        return Result<LoginResponse>.Failure(RefreshTokenErrors.Invalid);
    }
}
