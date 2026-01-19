using FluentValidation;
using Services.Abstractions.DTOs.Auth;

namespace Services.Validators.Auth;

/// <summary>
/// Login data validator
/// </summary>
public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.EmailOrPhone)
            .NotEmpty().WithMessage("Email or phone number is required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
