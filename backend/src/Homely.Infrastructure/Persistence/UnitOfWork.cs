using Homely.Domain.Abstractions;
using Homely.Domain.Exceptions;
using Homely.Infrastructure.Persistence.Mappings;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Homely.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyException(
                "Concurrency conflict when persisting changes.",
                exception);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.ExclusionViolation,
                ConstraintName: LeaseMapping.OverlappingDatesConstraint,
            })
        {
            throw new LeaseOverlapException(exception);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: RentalApplicationMapping.PendingApplicationIndex,
            })
        {
            throw new PendingApplicationConflictException(exception);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: LeaseTerminationRequestMapping.PendingRequestIndex,
            })
        {
            throw new PendingLeaseTerminationRequestConflictException(exception);
        }
    }
}
