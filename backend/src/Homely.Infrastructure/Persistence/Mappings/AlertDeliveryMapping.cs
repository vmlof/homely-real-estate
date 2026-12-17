using Homely.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Homely.Infrastructure.Persistence.Mappings;

internal sealed class AlertDeliveryMapping : IEntityTypeConfiguration<AlertDelivery>
{
    public void Configure(EntityTypeBuilder<AlertDelivery> builder)
    {
        builder.ToTable("alert_deliveries");
        builder.HasKey(delivery => new { delivery.AlertId, delivery.PropertyId });
        builder.Property(delivery => delivery.AlertId).HasColumnName("alert_id");
        builder.Property(delivery => delivery.PropertyId).HasColumnName("property_id");
        builder.HasOne<Alert>().WithMany().HasForeignKey(delivery => delivery.AlertId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Property>().WithMany().HasForeignKey(delivery => delivery.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
