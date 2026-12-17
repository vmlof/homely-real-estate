namespace Homely.Application.Common.DTOs;

public sealed record ApplicationPropertyResponse(
    int Id,
    string Name,
    IReadOnlyCollection<Guid> PhotoIds,
    IReadOnlyList<string> PhotoUrls,
    decimal PricePerMonth,
    string City,
    string Country);
