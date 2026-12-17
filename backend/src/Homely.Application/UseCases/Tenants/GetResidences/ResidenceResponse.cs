using Homely.Application.Common.DTOs;

namespace Homely.Application.UseCases.Tenants.GetResidences;

public sealed record ResidenceResponse(
    int LeaseId,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    bool CanWriteReview,
    decimal MonthlyRent,
    PropertyResponse Property);
