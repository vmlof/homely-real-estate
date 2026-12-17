using Homely.Domain.Entities;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class ManagerRepository : IManagerRepository
{
    private readonly AppDbContext _context;

    public ManagerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Manager?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Managers
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.UserId == id, cancellationToken);
    }

    public async Task<Manager?> GetUserByIdToUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Managers
            .FirstOrDefaultAsync(m => m.UserId == id, cancellationToken);
    }

    public async Task AddAsync(Manager manager, CancellationToken cancellationToken = default)
    {
        await _context.Managers.AddAsync(manager, cancellationToken);
    }
}