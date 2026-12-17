using FluentValidation;
using Homely.Domain.Entities;

namespace Homely.Application.UseCases.Leases.CreateTerminationRequest;

public sealed class CreateLeaseTerminationRequestValidator
    : AbstractValidator<CreateLeaseTerminationRequestCommand>
{
    public CreateLeaseTerminationRequestValidator()
    {
        RuleFor(command => command.LeaseId).GreaterThan(0);
        RuleFor(command => command.RequestedEndDate).NotEmpty();
        RuleFor(command => command.Message).MaximumLength(LeaseTerminationRequest.MaxMessageLength);
    }
}
