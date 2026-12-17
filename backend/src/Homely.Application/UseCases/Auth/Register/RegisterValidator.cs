using FluentValidation;
using Homely.Domain.Entities;
using Homely.Domain.Enums;

namespace Homely.Application.UseCases.Auth.Register;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required")
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is invalid.")
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"\A\+[1-9]\d{1,14}\z")
            .WithMessage("Phone number must include the country code, such as +5511999999999.");

        RuleFor(x => x.PassWord)
            .NotEmpty().WithMessage("Password is required.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.PassWord).WithMessage("Passwords do not match.");

        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage("Role is invalid.");
    }
}
