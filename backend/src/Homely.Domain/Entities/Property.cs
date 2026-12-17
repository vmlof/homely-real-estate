using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.ValueObjects;

namespace Homely.Domain.Entities;

public sealed class Property : Entity<int>
{
    public const int MaxPhotos = 7;
    public const int MaxNameLength = 150;
    public const int MaxDescriptionLength = 2000;

    private Property()
    {
    }

    private Property(
        string name,
        string description,
        decimal pricePerMonth,
        decimal securityDeposit,
        decimal applicationFee,
        bool isPetsAllowed,
        bool isParkingIncluded,
        int beds,
        float baths,
        int squareFeet,
        PropertyType propertyType,
        IReadOnlyCollection<Amenity> amenities,
        IReadOnlyCollection<HighLight> highlights,
        IReadOnlyCollection<Guid> photoIds,
        Location location,
        int managerId,
        DateTimeOffset postedAt)
    {
        Name = name;
        Description = description;
        PricePerMonth = pricePerMonth;
        SecurityDeposit = securityDeposit;
        ApplicationFee = applicationFee;
        IsPetsAllowed = isPetsAllowed;
        IsParkingIncluded = isParkingIncluded;
        Beds = beds;
        Baths = baths;
        SquareFeet = squareFeet;
        PropertyType = propertyType;
        _amenities = new List<Amenity>(amenities);
        _highlights = new List<HighLight>(highlights);
        _photoIds = new List<Guid>(photoIds);
        PostedDate = postedAt.UtcDateTime;
        AverageRating = 0;
        NumberOfReviews = 0;
        Location = location;
        ManagerId = managerId;
    }

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal PricePerMonth { get; private set; }
    public decimal? SixMonthRent { get; private set; }
    public decimal? TwelveMonthRent { get; private set; }
    public decimal SecurityDeposit { get; private set; }
    public decimal ApplicationFee { get; private set; }
    public bool IsPetsAllowed { get; private set; }
    public bool IsParkingIncluded { get; private set; }
    public int Beds { get; private set; }
    public float Baths { get; private set; }
    public int SquareFeet { get; private set; }
    public PropertyType PropertyType { get; private set; }
    private readonly List<Amenity> _amenities = [];
    private readonly List<HighLight> _highlights = [];
    private readonly List<Guid> _photoIds = [];
    public DateTime PostedDate { get; private set; }
    public bool IsMonitored { get; private set; } = true;
    public DateTimeOffset? LastMonitoringReportAtUtc { get; private set; }
    public Guid? MonitoringReservationId { get; private set; }
    public DateTimeOffset? MonitoringReservedUntilUtc { get; private set; }
    private readonly List<Review> _reviews = [];
    public int? NumberOfReviews { get; private set; }
    public float? AverageRating { get; private set; }


    public int LocationId { get; private set; }
    public Location Location { get; private set; } = null!;

    public int ManagerId { get; private set; }
    public Manager Manager { get; private set; } = null!;

    public IReadOnlyCollection<Amenity> Amenities => _amenities.AsReadOnly();
    public IReadOnlyCollection<HighLight> HighLights => _highlights.AsReadOnly();
    public IReadOnlyCollection<Guid> PhotoIds => _photoIds.AsReadOnly();
    public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

    public static Result<Property> Create(
        string name,
        string description,
        decimal pricePerMonth,
        decimal securityDeposit,
        decimal applicationFee,
        bool isPetsAllowed,
        bool isParkingIncluded,
        int beds,
        float baths,
        int squareFeet,
        PropertyType propertyType,
        IReadOnlyCollection<Amenity> amenities,
        IReadOnlyCollection<HighLight> highlights,
        IReadOnlyCollection<Guid> photoIds,
        Location location,
        int managerId,
        DateTimeOffset postedAt,
        decimal? sixMonthRent = null,
        decimal? twelveMonthRent = null)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > MaxNameLength)
            return Result<Property>.Failure(PropertyErrors.InvalidName);

        if (string.IsNullOrWhiteSpace(description) || description.Length > MaxDescriptionLength)
            return Result<Property>.Failure(PropertyErrors.InvalidDescription);

        if (!IsValidMonthlyRent(pricePerMonth))
            return Result<Property>.Failure(PropertyErrors.InvalidPricePerMonth);

        if ((sixMonthRent.HasValue && !IsValidMonthlyRent(sixMonthRent.Value)) ||
            (twelveMonthRent.HasValue && !IsValidMonthlyRent(twelveMonthRent.Value)))
            return Result<Property>.Failure(PropertyErrors.InvalidOfferedRent);

        if (securityDeposit <= 0)
            return Result<Property>.Failure(PropertyErrors.InvalidSecurityDeposit);

        if (applicationFee <= 0)
            return Result<Property>.Failure(PropertyErrors.InvalidApplicationFee);

        if (beds < 1 || beds > 10)
            return Result<Property>.Failure(PropertyErrors.InvalidBeds);

        if (!float.IsFinite(baths) || baths is < 1f or > 10f)
            return Result<Property>.Failure(PropertyErrors.InvalidBaths);

        if (squareFeet <= 0)
            return Result<Property>.Failure(PropertyErrors.InvalidSquareFeet);

        if (!Enum.IsDefined(propertyType))
            return Result<Property>.Failure(PropertyErrors.InvalidPropertyType);

        if (amenities is null || amenities.Count == 0 || amenities.Any(amenity =>
                !Enum.IsDefined(amenity)))
            return Result<Property>.Failure(PropertyErrors.InvalidAmenities);

        if (highlights is null || highlights.Count == 0 || highlights.Any(highlight =>
                !Enum.IsDefined(highlight)))
            return Result<Property>.Failure(PropertyErrors.InvalidHighlights);

        if (photoIds is null || photoIds.Contains(Guid.Empty))
            return Result<Property>.Failure(PropertyErrors.InvalidPhotoIds);

        if (photoIds.Count > MaxPhotos)
            return Result<Property>.Failure(PropertyErrors.MaxPhotosExceeded);

        if (location is null)
            return Result<Property>.Failure(PropertyErrors.InvalidLocation);

        if (managerId <= 0)
            return Result<Property>.Failure(PropertyErrors.InvalidManagerId);

        var property = new Property(
            name, description, pricePerMonth, securityDeposit, applicationFee,
            isPetsAllowed, isParkingIncluded, beds, baths, squareFeet,
            propertyType, amenities, highlights, photoIds, location, managerId, postedAt)
        {
            SixMonthRent = sixMonthRent,
            TwelveMonthRent = twelveMonthRent
        };

        return Result<Property>.Success(property);
    }

    public bool HasLeaseOffers => SixMonthRent.HasValue || TwelveMonthRent.HasValue;

    public DateOnly? GetAvailableFrom(DateOnly today, DateOnly? latestReservedEndDate)
    {
        if (!latestReservedEndDate.HasValue || latestReservedEndDate.Value < today)
            return today;

        var endDate = latestReservedEndDate.Value;
        return endDate == DateOnly.MaxValue ? null : endDate.AddDays(1);
    }

    public Result<bool> UpdatePricePerMonth(decimal newPricePerMonth)
    {
        if (!IsValidMonthlyRent(newPricePerMonth))
            return Result<bool>.Failure(PropertyErrors.InvalidPricePerMonth);

        var wasReduced = newPricePerMonth < PricePerMonth;
        PricePerMonth = newPricePerMonth;
        return Result<bool>.Success(wasReduced);
    }

    public ListingHealthAssessment EvaluateListingHealth(decimal? marketAverageRent, int activeApplicationsCount,
        int favoritesCount, int reviewsCount)
    {
        var recommendations = new List<string>();

        var photoPoints = _photoIds.Count switch { >= 5 => 25, >= 3 => 18, >= 1 => 10, _ => 0 };
        if (photoPoints < 25)
            recommendations.Add("Add at least five photos showing the main rooms and exterior.");

        var descriptionLength = string.IsNullOrWhiteSpace(Description) ? 0 : Description.Length;
        var descriptionPoints = descriptionLength switch { >= 120 => 15, >= 40 => 8, _ => 0 };
        if (descriptionPoints < 15)
            recommendations.Add("Expand the description to at least 120 characters with details about the layout and location.");

        var amenityPoints = _amenities.Count switch { >= 3 => 8, >= 1 => 4, _ => 0 };
        if (amenityPoints < 8)
            recommendations.Add("List at least three amenities available at the property.");

        var highlightPoints = _highlights.Count switch { >= 2 => 7, 1 => 3, _ => 0 };
        if (highlightPoints < 7)
            recommendations.Add("Add at least two highlights that distinguish the property.");

        var metadataPoints = 3;
        if (SquareFeet > 0)
            metadataPoints += 4;
        else
            recommendations.Add("Add the property's square footage.");

        if (SecurityDeposit > 0 && ApplicationFee >= 0)
            metadataPoints += 3;
        else
            recommendations.Add("Provide a positive security deposit and an application fee of zero or more.");

        var pricePositioning = ListingHealthAssessment.NoMarketData;
        decimal? priceDifferencePercentage = null;
        var pricePoints = 20;
        if (marketAverageRent.HasValue && marketAverageRent.Value > 0)
        {
            var averageRent = marketAverageRent.Value;
            var difference = (PricePerMonth - averageRent) / averageRent * 100m;
            priceDifferencePercentage = difference;
            pricePositioning = difference switch
            {
                < -10m => ListingHealthAssessment.BelowMarket,
                <= 5m => ListingHealthAssessment.Competitive,
                _ => ListingHealthAssessment.AboveMarket
            };
            if (pricePositioning == ListingHealthAssessment.AboveMarket)
            {
                pricePoints = difference <= 15m ? 10 : 0;
                recommendations.Add("Consider lowering the monthly rent to within 5% of comparable listings.");
            }
        }
        else
        {
            marketAverageRent = null;
        }

        var favoritePoints = favoritesCount switch { >= 3 => 5, >= 1 => 2, _ => 0 };
        if (favoritePoints < 5)
            recommendations.Add("Share the listing link through your rental channels to reach more renters.");

        var applicationPoints = activeApplicationsCount > 0 ? 5 : 0;
        if (applicationPoints == 0)
            recommendations.Add("Add available viewing times and invite interested renters to apply.");

        var reviewPoints = reviewsCount > 0 ? 5 : 0;
        if (reviewPoints == 0)
            recommendations.Add("Invite eligible tenants to leave a review about their experience.");

        var score = photoPoints + descriptionPoints + amenityPoints + highlightPoints + metadataPoints +
            pricePoints + favoritePoints + applicationPoints + reviewPoints;
        var assessment = ListingHealthAssessment.Create(score, pricePositioning, marketAverageRent,
            priceDifferencePercentage, recommendations);
        return assessment.IsSuccess ? assessment.Value : throw new InvalidOperationException(assessment.Error.Description);
    }

    public Result<Guid> ReserveMonitoringReport(DateTimeOffset now, TimeSpan frequency, TimeSpan reservationDuration)
    {
        if (frequency <= TimeSpan.Zero || reservationDuration <= TimeSpan.Zero)
            return PropertyErrors.InvalidMonitoringSchedule;

        var reference = LastMonitoringReportAtUtc ?? new DateTimeOffset(PostedDate, TimeSpan.Zero);
        if (!IsMonitored || reference > now - frequency || MonitoringReservedUntilUtc > now)
            return PropertyErrors.MonitoringNotDue;

        var reservationId = Guid.NewGuid();
        MonitoringReservationId = reservationId;
        MonitoringReservedUntilUtc = now.ToUniversalTime().Add(reservationDuration);
        return reservationId;
    }

    public Result EnsureMonitoringReportCanBeSent(
        Guid reservationId, DateTimeOffset now, TimeSpan sendTimeout)
    {
        if (sendTimeout <= TimeSpan.Zero)
            return Result.Failure(PropertyErrors.InvalidMonitoringSchedule);

        var reservedUntil = MonitoringReservedUntilUtc;
        if (MonitoringReservationId != reservationId ||
            !reservedUntil.HasValue || reservedUntil.Value - now <= sendTimeout)
            return Result.Failure(PropertyErrors.MonitoringReservationLost);

        return Result.Success();
    }

    public Result ConfirmMonitoringReport(Guid reservationId, DateTimeOffset sentAt)
    {
        var reference = LastMonitoringReportAtUtc ?? new DateTimeOffset(PostedDate, TimeSpan.Zero);
        var reservedUntil = MonitoringReservedUntilUtc;
        if (MonitoringReservationId != reservationId ||
            !reservedUntil.HasValue || sentAt < reference || sentAt >= reservedUntil.Value)
            return Result.Failure(PropertyErrors.MonitoringReservationLost);

        LastMonitoringReportAtUtc = sentAt.ToUniversalTime();
        MonitoringReservationId = null;
        MonitoringReservedUntilUtc = null;
        return Result.Success();
    }

    public decimal? GetOfferedRent(int durationMonths) => durationMonths switch
    {
        6 => SixMonthRent,
        12 => TwelveMonthRent,
        _ => null
    };

    private static bool IsValidMonthlyRent(decimal rent) =>
        rent is > 0 and <= 9999999999999999.99m && decimal.Round(rent, 2) == rent;


    public Result SubmitTenantReview(
        Lease? lease,
        DateTimeOffset submittedAt,
        int tenantId,
        string title,
        string message,
        int rating,
        bool updateOnly)
    {
        var day = DateOnly.FromDateTime(submittedAt.UtcDateTime);
        if (lease is null || lease.PropertyId != Id ||
            lease.TenantId != tenantId || !lease.HasStartedOn(day))
        {
            return Result.Failure(ReviewErrors.NoStartedLease);
        }

        var existingReview = GetTenantReview(tenantId);
        if (existingReview is not null)
            return UpdateReview(existingReview, title, message, rating);

        if (updateOnly)
            return Result.Failure(ReviewErrors.NotFound);

        var review = Review.Add(title, message, rating, tenantId, Id, submittedAt.UtcDateTime);
        return review.IsFailure ? review : AddReview(review.Value);
    }

    private Result AddReview(Review review)
    {
        if (review is null)
            return Result.Failure(ReviewErrors.InvalidReview);

        if (_reviews.Any(r => r.TenantId == review.TenantId))
            return Result.Failure(ReviewErrors.DuplicateReview);

        _reviews.Add(review);

        UpdateRating();

        return Result.Success();
    }

    private Result UpdateReview(Review review, string title, string message, int rating)
    {
        var result = review.Update(title, message, rating);
        if (result.IsFailure)
            return result;

        UpdateRating();
        return Result.Success();
    }

    public Result RemoveReview(int tenantId)
    {
        var review = GetTenantReview(tenantId);
        if (review is null)
            return Result.Failure(ReviewErrors.NotFound);

        _reviews.Remove(review);
        UpdateRating();
        return Result.Success();
    }

    private void UpdateRating()
    {
        NumberOfReviews = _reviews.Count;
        AverageRating = _reviews.Count == 0 ? 0 : (float)_reviews.Average(r => r.Rating);
    }

    public Review? GetTenantReview(int tenantId)
    {
        return _reviews.FirstOrDefault(r => r.TenantId == tenantId);
    }
}
