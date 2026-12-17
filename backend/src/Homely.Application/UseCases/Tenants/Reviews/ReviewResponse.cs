namespace Homely.Application.UseCases.Tenants.Reviews;

public sealed record ReviewResponse(
    string PropertyAddress,
    string PropertyCity,
    string? Title,
    string? Message,
    int Rating,
    DateTime CreatedOn,
    string UserName,
    bool CanEdit);
