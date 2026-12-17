using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class LocationErrors
{
    public static readonly Error InvalidAddress = new(
        "Location.InvalidAddress", "Address is required.", ErrorType.Validation);

    public static readonly Error InvalidCity = new(
        "Location.InvalidCity", "City is required.", ErrorType.Validation);

    public static readonly Error InvalidState = new(
        "Location.InvalidState", "State is required.", ErrorType.Validation);

    public static readonly Error InvalidCountry = new(
        "Location.InvalidCountry", "Country is required.", ErrorType.Validation);

    public static readonly Error InvalidPostalCode = new(
        "Location.InvalidPostalCode", "Postal code is required.", ErrorType.Validation);

    public static readonly Error InvalidLatitude = new(
        "Location.InvalidLatitude",
        "Latitude must be between -90 and 90 degrees.", ErrorType.Validation);

    public static readonly Error InvalidLongitude = new(
        "Location.InvalidLongitude",
        "Longitude must be between -180 and 180 degrees.", ErrorType.Validation);
}