using Homely.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Homely.Infrastructure.Persistence.Mappings;

public class AlertMapping : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("alerts");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(e => e.Email)
            .HasColumnName("email")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(e => e.City)
            .HasColumnName("city")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(e => e.MaxMonthlyRent)
            .HasColumnName("max_monthly_rent")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(e => e.MinimumBedRooms)
            .HasColumnName("minimum_bed_rooms")
            .IsRequired();

        builder.Property(e => e.IsPetAllowed)
            .HasColumnName("is_pet_allowed")
            .IsRequired();

        builder.Property(e => e.IsParkingIncluded)
            .HasColumnName("is_parking_included")
            .IsRequired();

        builder.Property(e => e.Frequency)
            .HasColumnName("frequency")
            .IsRequired();

        builder.Property(e => e.LastTriggeredAt)
            .HasColumnName("last_triggered_at")
            .IsRequired(false);

        builder.Property(e => e.DeliveryReservationId)
            .HasColumnName("delivery_reservation_id");

        builder.Property(e => e.DeliveryReservedUntilUtc)
            .HasColumnName("delivery_reserved_until_utc");

        builder.Property(e => e.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasOne(e => e.Tenant)
            .WithMany()
            .HasForeignKey(e => e.TenantId)
            .HasConstraintName("fk_alerts_tenant_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.TenantId)
            .HasDatabaseName("ix_alerts_tenant_id");

        builder.HasIndex(p => new { p.IsActive, p.Frequency })
            .HasDatabaseName("ix_alerts_is_active_frequency");
    }
}
