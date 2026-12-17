using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class PropertyErrors
{
    public static Error InvalidInput(string message) =>
        new("Property.InvalidInput", message, ErrorType.Validation);

    public static readonly Error InvalidId = new(
        "Property.InvalidId", "Invalid property ID.", ErrorType.Validation);

    public static readonly Error InvalidName = new(
        "Property.InvalidName", $"Name must contain between 1 and {Property.MaxNameLength} characters.", ErrorType.Validation);

    public static readonly Error InvalidDescription = new(
        "Property.InvalidDescription",
        $"Description must contain between 1 and {Property.MaxDescriptionLength} characters.", ErrorType.Validation);

    public static readonly Error InvalidPricePerMonth = new(
        "Property.InvalidPricePerMonth",
        "Monthly rent must be positive and fit within 18 digits, including up to two decimal places.", ErrorType.Validation);

    public static readonly Error PriceUpdateConflict = new(
        "Property.PriceUpdateConflict", "The property changed while updating its rent. Please try again.", ErrorType.Conflict);

    public static readonly Error InvalidListingHealthScore = new(
        "Property.InvalidListingHealthScore", "Listing health score must be between 0 and 100.", ErrorType.Validation);

    public static readonly Error InvalidListingPricePositioning = new(
        "Property.InvalidListingPricePositioning", "Invalid listing price positioning.", ErrorType.Validation);

    public static readonly Error InvalidListingHealthRecommendations = new(
        "Property.InvalidListingHealthRecommendations", "Listing health recommendations must be provided.", ErrorType.Validation);

    public static readonly Error InvalidOfferedRent = new(
        "Property.InvalidOfferedRent",
        "Lease offers require a positive monthly rent with up to two decimal places.", ErrorType.Validation);

    public static readonly Error InvalidSecurityDeposit = new(
        "Property.InvalidSecurityDeposit",
        "Security deposit must be positive.", ErrorType.Validation);

    public static readonly Error InvalidApplicationFee = new(
        "Property.InvalidApplicationFee",
        "Application fee must be positive.", ErrorType.Validation);

    public static readonly Error InvalidBeds = new(
        "Property.InvalidBeds",
        "Beds must be between 1 and 10.", ErrorType.Validation);

    public static readonly Error InvalidBaths = new(
        "Property.InvalidBaths",
        "Baths must be between 1 and 10.", ErrorType.Validation);

    public static readonly Error InvalidSquareFeet = new(
        "Property.InvalidSquareFeet",
        "Square footage must be positive.", ErrorType.Validation);

    public static readonly Error InvalidPropertyType = new(
        "Property.InvalidPropertyType",
        "Invalid property type.", ErrorType.Validation);

    public static readonly Error InvalidAmenities = new(
        "Property.InvalidAmenities",
        "Amenities must contain at least one item and only valid values.",
        ErrorType.Validation);

    public static readonly Error InvalidHighlights = new(
        "Property.InvalidHighlights",
        "Highlights must contain at least one item and and only valid values.",
        ErrorType.Validation);

    public static readonly Error InvalidPhotoIds = new(
        "Property.InvalidPhotoIds",
        "Photo IDs must be provided and must be non-empty GUIDs.", ErrorType.Validation);

    public static readonly Error MaxPhotosExceeded = new(
        "Property.MaxPhotosExceeded", $"At most {Property.MaxPhotos} photos are allowed.", ErrorType.Validation);

    public static readonly Error InvalidLocation = new(
        "Property.InvalidLocation", "Location is required.", ErrorType.Validation);

    public static readonly Error InvalidManagerId = new(
        "Property.InvalidManagerId", "Invalid manager ID.", ErrorType.Validation);

    public static readonly Error NotFound = new(
        "Property.NotFound", "Property not found.", ErrorType.NotFound);

    public static readonly Error PhotoNotFound = new(
        "Property.PhotoNotFound", "Property photo not found.", ErrorType.NotFound);

    public static readonly Error InvalidMonitoringSchedule = new(
        "Property.InvalidMonitoringSchedule", "Monitoring intervals must be positive.", ErrorType.Validation);

    public static readonly Error MonitoringNotDue = new(
        "Property.MonitoringNotDue", "The property is not due for a monitoring report.", ErrorType.Conflict);

    public static readonly Error MonitoringReservationLost = new(
        "Property.MonitoringReservationLost", "The monitoring report reservation is no longer valid.", ErrorType.Conflict);

    public static readonly Error PropertiesNotFound = new(
        "Properties.NotFound", "Properties not found.", ErrorType.NotFound);
}
