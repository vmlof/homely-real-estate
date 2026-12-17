using Homely.Domain.Entities;

namespace Homely.Application.UseCases.Properties.Monitoring.DailyReport;

public interface IDailyReportManagerRepository
{
    Task<Manager?> GetByUserIdAsync(int userId, CancellationToken cancellationToken);
}