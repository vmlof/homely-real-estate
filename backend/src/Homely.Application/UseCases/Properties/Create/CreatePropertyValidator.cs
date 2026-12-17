using Homely.Application.Services.Photos;
using FluentValidation;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Entities;

namespace Homely.Application.UseCases.Properties.Create;

public sealed class CreatePropertyValidator
    : AbstractValidator<CreatePropertyCommand>
{
    public CreatePropertyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(Property.MaxNameLength);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(Property.MaxDescriptionLength);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(255);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);

        RuleFor(x => x.PricePerMonth).GreaterThan(0).PrecisionScale(18, 2, true);
        RuleFor(x => x.SecurityDeposit).GreaterThan(0).PrecisionScale(18, 2, true);
        RuleFor(x => x.ApplicationFee).GreaterThan(0).PrecisionScale(18, 2, true);

        RuleFor(x => x.Beds).InclusiveBetween(1, 10);
        RuleFor(x => x.Baths).InclusiveBetween(1f, 10f);
        RuleFor(x => x.SquareFeet).GreaterThan(0);
        RuleFor(x => x.PropertyType).IsInEnum();

        RuleFor(x => x.Amenities).NotEmpty();
        RuleForEach(x => x.Amenities).IsInEnum();
        RuleFor(x => x.Highlights).NotEmpty();
        RuleForEach(x => x.Highlights).IsInEnum();

        RuleFor(x => x.Latitude).NotNull().InclusiveBetween(-90d, 90d);
        RuleFor(x => x.Longitude).NotNull().InclusiveBetween(-180d, 180d);

        RuleFor(x => x.Photos)
            .Must(photos => photos.Count <= Property.MaxPhotos)
            .WithMessage($"At most {Property.MaxPhotos} photos are allowed.");

        RuleForEach(x => x.Photos)
            .Must(file => file.Length is > 0 and <= PropertyPhotoPolicy.MaxBytesPerPhoto)
            .WithMessage($"Each photo must contain between 1 and {PropertyPhotoPolicy.MaxBytesPerPhoto} bytes.");
    }
}
