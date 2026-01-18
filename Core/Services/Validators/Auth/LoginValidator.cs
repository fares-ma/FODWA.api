using FluentValidation;
using Services.Abstractions.DTOs.Auth;

namespace Services.Validators.Auth;

/// <summary>
/// مدقق بيانات تسجيل الدخول
/// </summary>
public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.EmailOrPhone)
            .NotEmpty().WithMessage("البريد الإلكتروني أو رقم الهاتف مطلوب");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("كلمة المرور مطلوبة");
    }
}
