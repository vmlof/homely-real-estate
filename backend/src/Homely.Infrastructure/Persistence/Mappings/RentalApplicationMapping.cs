using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Homely.Infrastructure.Persistence.Mappings;

public class RentalApplicationMapping : IEntityTypeConfiguration<RentalApplication>
{
    internal const string PendingApplicationIndex = "ux_applications_pending_tenant_property";

    public void Configure(EntityTypeBuilder<RentalApplication> builder)
    {
        builder.ToTable("applications");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.ApplicationDate)
            .HasColumnName("application_date");

        builder.Property(e => e.PreferredMoveInDate)
            .HasColumnName("preferred_move_in_date")
            .HasColumnType("date");

        builder.Property(e => e.RequestedLeaseMonths)
            .HasColumnName("requested_lease_months");

        builder.Property(e => e.OfferedMonthlyRent)
            .HasColumnName("offered_monthly_rent")
            .HasPrecision(18, 2);

        builder.Property(e => e.OfferedSecurityDeposit)
            .HasColumnName("offered_security_deposit")
            .HasPrecision(18, 2);

        builder.Property(e => e.OfferedApplicationFee)
            .HasColumnName("offered_application_fee")
            .HasPrecision(18, 2);

        builder.Property(e => e.ApprovedAt)
            .HasColumnName("approved_at");

        builder.Property(e => e.DeniedAt)
            .HasColumnName("denied_at");

        builder.Property(e => e.Status)
            .HasColumnName("status")
            .IsConcurrencyToken();

        builder.Property(e => e.PropertyId)
            .HasColumnName("property_id");

        builder.Property(e => e.TenantId)
            .HasColumnName("tenant_id");

        builder.Property(e => e.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Email)
            .HasColumnName("email")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.Message)
            .HasColumnName("message")
            .HasMaxLength(1000);

        builder.Property(e => e.LeaseId)
            .HasColumnName("lease_id");

        builder.HasOne(a => a.Property)
            .WithMany()
            .HasForeignKey(a => a.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Tenant)
            .WithMany(t => t.Applications)
            .HasForeignKey(a => a.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Lease)
            .WithOne()
            .HasForeignKey<RentalApplication>(a => a.LeaseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => a.PropertyId)
            .HasDatabaseName("ix_applications_property_id");

        builder.HasIndex(a => a.TenantId)
            .HasDatabaseName("ix_applications_tenant_id");

        builder.HasIndex(a => new { a.TenantId, a.PropertyId })
            .IsUnique()
            .HasFilter($"status = {(int)ApplicationStatus.Pending}")
            .HasDatabaseName(PendingApplicationIndex);

        builder.HasIndex(a => a.LeaseId)
            .IsUnique()
            .HasDatabaseName("ix_applications_lease_id");
    }
}
