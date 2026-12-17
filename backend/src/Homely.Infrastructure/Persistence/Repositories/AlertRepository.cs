using Homely.Domain.Entities;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class AlertRepository : IAlertRepository
{
    private readonly AppDbContext _context;

    public AlertRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Alert alert, CancellationToken cancellationToken = default)
    {
        await _context.Alerts.AddAsync(alert, cancellationToken);
    }

    public async Task<Alert?> GetByIdAsync(int id, int tenantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Alerts
            .AsNoTracking()
            .FirstOrDefaultAsync(al => al.Id == id && al.TenantId == tenantId, cancellationToken);
    }

    public async Task<Alert?> GetToUpdateByIdAsync(int id, int tenantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Alerts
            .FirstOrDefaultAsync(al => al.Id == id && al.TenantId == tenantId, cancellationToken);
    }

    public async Task<List<Alert>> GetAllAsync(int tenantId, CancellationToken cancellationToken = default)
    {
        return await _context.Alerts
            .Where(alert => alert.TenantId == tenantId)
            .AsNoTracking()
            .OrderByDescending(alert => alert.Id)
            .ToListAsync(cancellationToken);
    }

    public void Delete(Alert alert, CancellationToken cancellationToken = default)
    {
        _context.Alerts.Remove(alert);
    }
}