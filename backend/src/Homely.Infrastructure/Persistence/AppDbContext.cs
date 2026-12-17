using Homely.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Property> Properties { get; set; } = null!;
    public DbSet<FavoriteProperty> FavoriteProperties { get; set; } = null!;
    public DbSet<Alert> Alerts { get; set; } = null!;
    public DbSet<Lease> Leases { get; set; } = null!;
    public DbSet<LeaseTerminationRequest> LeaseTerminationRequests { get; set; } = null!;

    public DbSet<Location> Locations { get; set; } = null!;
    public DbSet<RentalApplication> Applications { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Manager> Managers { get; set; } = null!;
    public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<Session> RefreshSessions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DependencyInjection).Assembly);
    }
}