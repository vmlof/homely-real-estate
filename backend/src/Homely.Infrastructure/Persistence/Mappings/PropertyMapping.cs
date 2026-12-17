using Homely.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Homely.Infrastructure.Persistence.Mappings;

public class PropertyMapping : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("properties");

        builder.Property(e => e.SixMonthRent)
            .HasColumnName("six_month_rent")
            .HasPrecision(18, 2);

        builder.Property(e => e.TwelveMonthRent)
            .HasColumnName("twelve_month_rent")
            .HasPrecision(18, 2);

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .IsRequired();
        
        builder.Property(e => e.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasColumnName("description")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(e => e.PricePerMonth)
            .HasColumnName("price_per_month")
            .HasColumnType("decimal(18,2)")
            .IsConcurrencyToken()
            .IsRequired();

        builder.Property(e => e.SecurityDeposit)
            .HasColumnName("security_deposit")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(e => e.ApplicationFee)
            .HasColumnName("application_fee")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(e => e.IsPetsAllowed)
            .HasColumnName("is_pets_allowed")
            .IsRequired();

        builder.Property(e => e.IsParkingIncluded)
            .HasColumnName("is_parking_included")
            .IsRequired();

        builder.Property(e => e.Beds)
            .HasColumnName("beds")
            .IsRequired();

        builder.Property(e => e.Baths)
            .HasColumnName("baths")
            .IsRequired();

        builder.Property(e => e.SquareFeet)
            .HasColumnName("square_feet")
            .IsRequired();
        
        builder.Property(e => e.PropertyType)
            .HasColumnName("property_type")
            .IsRequired();

        builder.Property(e => e.Amenities)
            .HasColumnName("amenities")
            .HasField("_amenities")
            .HasColumnType("amenity[]")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired();

        builder.Property(e => e.HighLights)
            .HasColumnName("highlights")
            .HasField("_highlights")
            .HasColumnType("highlight[]")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired();
        
        builder.Property(e => e.PhotoIds)
            .HasColumnName("photo_ids")
            .HasField("_photoIds")
            .HasColumnType("uuid[]")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired();

        builder.Property(e => e.PostedDate)
            .HasColumnName("posted_date")
            .IsRequired();

        builder.Property(e => e.IsMonitored)
            .HasColumnName("is_monitored")
            .HasDefaultValue(true);

        builder.Property(e => e.LastMonitoringReportAtUtc)
            .HasColumnName("last_monitoring_report_at_utc");

        builder.Property(e => e.MonitoringReservationId)
            .HasColumnName("monitoring_reservation_id")
            .IsConcurrencyToken();

        builder.Property(e => e.MonitoringReservedUntilUtc)
            .HasColumnName("monitoring_reserved_until_utc");

        builder.Property(e => e.NumberOfReviews)
            .HasColumnName("number_of_reviews")
            .IsConcurrencyToken();
        
        builder.Property(e => e.AverageRating)
            .HasColumnName("average_rating")
            .IsConcurrencyToken();
        

        builder.Property(e => e.LocationId)
            .HasColumnName("location_id")
            .IsRequired();

        builder.Property(e => e.ManagerId)
            .HasColumnName("manager_id")
            .IsRequired();

        builder.HasOne(p => p.Manager)
            .WithMany(m => m.Properties)
            .HasForeignKey(p => p.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Location)
            .WithOne(l => l.Property)
            .HasForeignKey<Property>(p => p.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Reviews)
            .WithOne(r => r.Property)
            .HasForeignKey(r => r.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Reviews)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(p => p.ManagerId)
            .HasDatabaseName("ix_properties_manager_id");

        builder.HasIndex(p => p.LocationId)
            .IsUnique()
            .HasDatabaseName("ix_properties_location_id");
    }
}
