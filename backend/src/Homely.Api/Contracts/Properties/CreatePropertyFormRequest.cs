using Homely.Domain.Enums;

namespace Homely.Api.Contracts.Properties;

public sealed class CreatePropertyFormRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerMonth { get; set; }
    public decimal? SixMonthRent { get; set; }
    public decimal? TwelveMonthRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public decimal ApplicationFee { get; set; }
    public bool IsPetsAllowed { get; set; }
    public bool IsParkingIncluded { get; set; }
    public int Beds { get; set; }
    public float Baths { get; set; }
    public int SquareFeet { get; set; }
    public PropertyType PropertyType { get; set; }
    public Amenity[] Amenities { get; set; } = [];
    public HighLight[] Highlights { get; set; } = [];
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public List<IFormFile> Photos { get; set; } = [];
}
