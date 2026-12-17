using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Homely.Infrastructure.Persistence.Mappings;

public sealed class LeaseTerminationRequestMapping : IEntityTypeConfiguration<LeaseTerminationRequest>
{
    internal const string PendingRequestIndex = "ux_lease_termination_requests_pending_lease";

    public void Configure(EntityTypeBuilder<LeaseTerminationRequest> builder)
    {
        builder.ToTable("lease_termination_requests");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("id");

        builder.Property(r => r.LeaseId)
            .HasColumnName("lease_id");

        builder.Property(r => r.RequestedEndDate)
            .HasColumnName("requested_end_date")
            .HasColumnType("date");

        builder.Property(r => r.LeaseEndDateAtSubmission)
            .HasColumnName("lease_end_date_at_submission")
            .HasColumnType("date");

        builder.Property(request => request.Message)
            .HasColumnName("message")
            .HasMaxLength(LeaseTerminationRequest.MaxMessageLength);

        builder.Property(r => r.SubmittedAt)
            .HasColumnName("submitted_at");

        builder.Property(r => r.Status)
            .HasColumnName("status")
            .IsConcurrencyToken();

        builder.Property(r => r.ApprovedEndDate)
            .HasColumnName("approved_end_date")
            .HasColumnType("date");

        builder.Property(r => r.DecidedAt)
            .HasColumnName("decided_at");

        builder.HasOne(r => r.Lease)
            .WithMany()
            .HasForeignKey(r => r.LeaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.LeaseId, PendingRequestIndex)
            .IsUnique()
            .HasFilter($"status = {(int)LeaseTerminationRequestStatus.Pending}")
            .HasDatabaseName(PendingRequestIndex);
    }
}