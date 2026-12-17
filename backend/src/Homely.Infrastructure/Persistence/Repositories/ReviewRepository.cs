using Homely.Domain.Entities;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Review>> GetByPropertyAsync(int propertyId, CancellationToken cancellationToken)
    {
        return _context.Set<Review>()
            .AsNoTracking()
            .Where(review => 
                review.PropertyId == propertyId && review.Rating >= 1 && review.Rating <= 5)
            .Include(review => review.Tenant)
            .OrderByDescending(review => review.CreatedAt)
            .ThenBy(review => review.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Review>> GetByTenantAsync(int tenantId, CancellationToken cancellationToken)
    {
        return await _context.Set<Review>()
            .AsNoTracking()
            .Where(review => review.TenantId == tenantId)
            .Include(review => review.Property)
            .ThenInclude(property => property.Location)
            .OrderByDescending(review => review.CreatedAt)
            .ThenBy(review => review.Id)
            .ToListAsync(cancellationToken);
    }
}