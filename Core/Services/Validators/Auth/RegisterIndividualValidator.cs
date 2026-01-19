using FluentValidation;
using Services.Abstractions.DTOs.Auth;

namespace Services.Validators.Auth;

/// <summary>
/// Individual user registration data validator
/// </summary>
public class RegisterIndividualValidator : AbstractValidator<RegisterIndividualDto>
{
    public RegisterIndividualValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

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
        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("City name is too long")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.AboutMe)
            .MaximumLength(700).WithMessage("About me must not exceed 700 characters")
            .When(x => !string.IsNullOrEmpty(x.AboutMe));

        RuleFor(x => x.DateOfBirth)
            .Must(BeAValidAge).WithMessage("Age must be between 13 and 120 years")
            .When(x => x.DateOfBirth.HasValue);
    }

    private static bool BeAValidAge(DateOnly? dateOfBirth)
    {
        if (!dateOfBirth.HasValue) return true;
        
        var age = DateTime.Today.Year - dateOfBirth.Value.Year;
        if (DateTime.Today.DayOfYear < dateOfBirth.Value.DayOfYear) age--;
        
        return age is >= 13 and <= 120;
    }
}
