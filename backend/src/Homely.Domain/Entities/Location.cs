using Homely.Domain.Common;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed record Coordinate(double Latitude, double Longitude);

public sealed class Location : Entity<int>
{
    private Location()
    {
        Coordinates = null!;
    }

    private Location(
        string address,
        string city,
        string state,
        string country,
        string postalCode,
        double latitude,
        double longitude)
    {
        Address = address;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
        SetCoordinates(latitude, longitude);
    }

    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;

    public string PostalCode { get; private set; } = string.Empty;
    public Coordinate Coordinates { get; private set; }

    public Property? Property { get; set; }

    public static Result<Location> Create(
        string address,
        string city,
        string state,
        string country,
        string postalCode,
        double latitude,
        double longitude)
    {
        if (string.IsNullOrWhiteSpace(address))
            return Result<Location>.Failure(LocationErrors.InvalidAddress);

        if (string.IsNullOrWhiteSpace(city))
            return Result<Location>.Failure(LocationErrors.InvalidCity);

        if (string.IsNullOrWhiteSpace(state))
            return Result<Location>.Failure(LocationErrors.InvalidState);

        if (string.IsNullOrWhiteSpace(country))
            return Result<Location>.Failure(LocationErrors.InvalidCountry);

        if (string.IsNullOrWhiteSpace(postalCode))
            return Result<Location>.Failure(LocationErrors.InvalidPostalCode);

        if (latitude is < -90 or > 90 || double.IsNaN(latitude))
        {
            return Result<Location>.Failure(LocationErrors.InvalidLatitude);
        }

        if (longitude is < -180 or > 180 || double.IsNaN(longitude))
        {
            return Result<Location>.Failure(LocationErrors.InvalidLongitude);
        }

        var location = new Location(
            address, city, state, country, postalCode, latitude, longitude);

        return Result<Location>.Success(location);
    }

    private void SetCoordinates(double latitude, double longitude)
    {
        Coordinates = new Coordinate(latitude, longitude);
    }
}
