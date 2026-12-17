namespace Homely.Application.UseCases.Tenants.Reviews.GetList;

public sealed record TenantReviewItem(
    ReviewResponse Review,
    ReviewPropertyResponse Property,
    DateOnly? LeaseStart,
    DateOnly? LeaseEnd);

public sealed record ReviewPropertyResponse(int Id, string Name, IReadOnlyList<string> PhotoUrls);
