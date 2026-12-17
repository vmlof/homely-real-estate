using Homely.Domain.Entities;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class SessionRepository : ISessionRepository
{
    private readonly AppDbContext _context;

    public SessionRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task AddAsync(Session session, CancellationToken cancellationToken)
    {
        await _context.RefreshSessions.AddAsync(session, cancellationToken);
    }

    public async Task<Session?> GetByTokenHashAsync(string tokenHash,
        CancellationToken cancellationToken)
    {
        return await _context.RefreshSessions
            .Include(s => s.Tokens)
            .FirstOrDefaultAsync(
                s => s.Tokens.Any(t => t.TokenHash == tokenHash),
                cancellationToken);
    }

    public Task<Session?> ReloadByTokenHashAsync(Session session, string tokenHash,
        CancellationToken cancellationToken)
    {
        foreach (var token in session.Tokens.ToArray())
            _context.Entry(token).State = EntityState.Detached;

        _context.Entry(session).State = EntityState.Detached;
        return GetByTokenHashAsync(tokenHash, cancellationToken);
    }
}