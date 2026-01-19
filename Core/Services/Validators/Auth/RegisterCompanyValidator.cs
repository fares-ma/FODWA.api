using FluentValidation;
using Services.Abstractions.DTOs.Auth;

namespace Services.Validators.Auth;

/// <summary>
/// Company registration data validator
/// </summary>
public class RegisterCompanyValidator : AbstractValidator<RegisterCompanyDto>
{
    public RegisterCompanyValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Company name is required")
            .MinimumLength(2).WithMessage("Company name must be at least 2 characters")
            .MaximumLength(200).WithMessage("Company name must not exceed 200 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(256).WithMessage("Email is too long");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^\+?[0-9]{8,15}$").WithMessage("Invalid phone number format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches(@"[A-Z]").WithMessage("Password must contain an uppercase letter")
            .Matches(@"[a-z]").WithMessage("Password must contain a lowercase letter")
            .Matches(@"[0-9]").WithMessage("Password must contain a digit");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Confirm password is required")
            .Equal(x => x.Password).WithMessage("Password and confirmation do not match");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .MaximumLength(100).WithMessage("Country name is too long");

        RuleFor(x => x.AcceptTerms)
            .Equal(true).WithMessage("You must accept the terms and conditions");

        // Optional fields
        RuleFor(x => x.TaxNumber)
            .MaximumLength(50).WithMessage("Tax number is too long")
            .When(x => !string.IsNullOrEmpty(x.TaxNumber));

        RuleFor(x => x.AboutMe)
            .MaximumLength(700).WithMessage("About must not exceed 700 characters")
            .When(x => !string.IsNullOrEmpty(x.AboutMe));
    }
}
