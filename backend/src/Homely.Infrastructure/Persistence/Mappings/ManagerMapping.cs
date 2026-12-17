using Homely.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Homely.Infrastructure.Persistence.Mappings;

public class ManagerMapping : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("managers");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(e => e.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.LastDailyReportAtUtc)
            .HasColumnName("last_daily_report_at_utc");

        builder.Property(e => e.DailyReportReservationId)
            .HasColumnName("daily_report_reservation_id")
            .IsConcurrencyToken();

        builder.Property(e => e.DailyReportReservedUntilUtc)
            .HasColumnName("daily_report_reserved_until_utc");

        builder.HasOne(e => e.User)
            .WithOne()
            .HasForeignKey<Manager>(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}