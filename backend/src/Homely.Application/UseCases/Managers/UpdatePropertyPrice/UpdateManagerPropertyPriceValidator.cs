using FluentValidation;
using Homely.Domain.Errors;

namespace Homely.Application.UseCases.Managers.UpdatePropertyPrice;

public sealed class UpdateManagerPropertyPriceValidator : AbstractValidator<UpdateManagerPropertyPriceCommand>
{
    public UpdateManagerPropertyPriceValidator()
    {
        RuleFor(command => command.PropertyId).GreaterThan(0)
            .WithMessage(PropertyErrors.InvalidId.Description);

        RuleFor(command => command.PricePerMonth).Cascade(CascadeMode.Stop)
            .GreaterThan(0m).WithMessage(PropertyErrors.InvalidPricePerMonth.Description)
            .PrecisionScale(18, 2, true).WithMessage(PropertyErrors.InvalidPricePerMonth.Description);
    }
}
