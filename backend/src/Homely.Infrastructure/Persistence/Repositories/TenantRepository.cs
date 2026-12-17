using Homely.Domain.Entities;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class TenantRepository : ITenantRepository
{
    private readonly AppDbContext _context;

    public TenantRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Tenant?> GetUserByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.UserId == id, cancellationToken);
    }

    public async Task<Tenant?> GetUserByIdToUpdateAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Tenants
            .Include(t => t.FavoriteProperties)
            .FirstOrDefaultAsync(t => t.UserId == id, cancellationToken);
    }


    public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        await _context.Tenants.AddAsync(tenant, cancellationToken);
    }

    public async Task<List<Property>> GetFavoritesAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.FavoriteProperties.AsNoTracking()
            .Where(fp => fp.TenantId == id)
            .Include(fp => fp.Property)
            .ThenInclude(p => p.Location)
            .Select(fp => fp.Property)
            .ToListAsync(cancellationToken);
    }
}
