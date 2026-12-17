using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface ISessionRepository
{
    Task AddAsync(Session session,
        CancellationToken cancellationToken = default);

    Task<Session?> GetByTokenHashAsync(string tokenHash,
        CancellationToken cancellationToken = default);

    Task<Session?> ReloadByTokenHashAsync(Session session, string tokenHash,
        CancellationToken cancellationToken = default);
}