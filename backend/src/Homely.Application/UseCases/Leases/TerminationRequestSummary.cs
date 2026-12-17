using Homely.Domain.Entities;

namespace Homely.Application.UseCases.Leases;

public sealed record TerminationRequestSummary(
    int Id,
    string Status,
    DateOnly RequestedEndDate,
    DateOnly LeaseEndDateAtSubmission,
    string? Message,
    DateTimeOffset SubmittedAt,
    DateOnly? ApprovedEndDate,
    DateTimeOffset? DecidedAt)
{
    public static TerminationRequestSummary From(LeaseTerminationRequest request)
    {
        return new(request.Id, request.Status.ToString(), request.RequestedEndDate,
            request.LeaseEndDateAtSubmission, request.Message, request.SubmittedAt,
            request.ApprovedEndDate, request.DecidedAt);
    }
}