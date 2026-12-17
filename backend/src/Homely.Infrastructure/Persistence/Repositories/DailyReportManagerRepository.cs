using Homely.Application.UseCases.Properties.Monitoring.DailyReport;
using Homely.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class DailyReportManagerRepository(AppDbContext context) : IDailyReportManagerRepository
{
    public Task<Manager?> GetByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        return context.Managers
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);
    }
}