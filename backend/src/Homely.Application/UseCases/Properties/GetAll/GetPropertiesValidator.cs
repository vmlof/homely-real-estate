using FluentValidation;

namespace Homely.Application.UseCases.Properties.GetAll;

public sealed class GetPropertiesValidator : AbstractValidator<GetPropertiesQuery>
{
    public GetPropertiesValidator()
    {
        RuleFor(x => x.PriceMin).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PriceMax).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PriceMax).GreaterThanOrEqualTo(x => x.PriceMin)
            .When(x => x.PriceMin.HasValue && x.PriceMax.HasValue);
        RuleFor(x => x.Beds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Baths).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SquareFeetMin).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SquareFeetMax).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SquareFeetMax).GreaterThanOrEqualTo(x => x.SquareFeetMin)
            .When(x => x.SquareFeetMin.HasValue && x.SquareFeetMax.HasValue);
        RuleFor(x => x.PropertyType).IsInEnum();
        RuleForEach(x => x.Amenities).IsInEnum();
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x).Must(x => x.Latitude.HasValue == x.Longitude.HasValue)
            .WithMessage("Latitude and longitude must be provided together.");
        RuleForEach(x => x.FavoriteIds).GreaterThan(0);
    }
}
