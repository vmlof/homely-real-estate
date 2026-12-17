using Homely.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Homely.Infrastructure.Persistence.Mappings;

public class ReviewMapping : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("reviews");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id");
        
        builder.Property(e => e.TenantId)
            .HasColumnName("tenant_id");

        builder.Property(e => e.Title)
            .HasColumnName("title")
            .HasMaxLength(150);

        builder.Property(e => e.Message)
            .HasColumnName("message")
            .HasMaxLength(255);

        builder.Property(e => e.Rating)
            .HasColumnName("rating")
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
        
        builder.Property(e => e.PropertyId)
            .HasColumnName("property_id");

        builder.HasIndex(e => new { e.TenantId, e.PropertyId })
            .IsUnique()
            .HasDatabaseName("ix_reviews_tenant_property");
    }
}
