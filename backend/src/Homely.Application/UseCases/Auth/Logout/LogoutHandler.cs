using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Auth.Logout;

public sealed class LogoutHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public LogoutHandler(ISessionRepository sessionRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _sessionRepository = sessionRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Result.Success();

        var hash = RefreshTokenHasher.Hash(request.RefreshToken);
        var session = await _sessionRepository.GetByTokenHashAsync(hash, cancellationToken);

        const int maxAttempts = 3;

        for (var attempt = 1; session is not null && !session.IsRevoked; attempt++)
        {
            session.Revoke(_timeProvider.GetUtcNow().UtcDateTime);

            try
            {
                await _unitOfWork.CommitAsync(cancellationToken);
                return Result.Success();
            }
            catch (ConcurrencyException) when (attempt < maxAttempts)
            {
                session = await _sessionRepository.ReloadByTokenHashAsync(session, hash, cancellationToken);
            }
        }

        return Result.Success();
    }
}
