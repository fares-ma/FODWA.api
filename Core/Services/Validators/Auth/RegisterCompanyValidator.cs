using FluentValidation;
using Services.Abstractions.DTOs.Auth;

namespace Services.Validators.Auth;

/// <summary>
/// مدقق بيانات تسجيل الشركة
/// </summary>
public class RegisterCompanyValidator : AbstractValidator<RegisterCompanyDto>
{
    public RegisterCompanyValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("اسم الشركة مطلوب")
            .MinimumLength(2).WithMessage("اسم الشركة يجب أن يكون حرفين على الأقل")
            .MaximumLength(200).WithMessage("اسم الشركة يجب ألا يتجاوز 200 حرف");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
            .EmailAddress().WithMessage("البريد الإلكتروني غير صالح")
            .MaximumLength(256).WithMessage("البريد الإلكتروني طويل جداً");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("رقم الهاتف مطلوب")
            .Matches(@"^\+?[0-9]{8,15}$").WithMessage("رقم الهاتف غير صالح");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("كلمة المرور مطلوبة")
            .MinimumLength(8).WithMessage("كلمة المرور يجب أن تكون 8 أحرف على الأقل")
            .Matches(@"[A-Z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف كبير")
            .Matches(@"[a-z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف صغير")
            .Matches(@"[0-9]").WithMessage("كلمة المرور يجب أن تحتوي على رقم");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("تأكيد كلمة المرور مطلوب")
            .Equal(x => x.Password).WithMessage("كلمة المرور وتأكيدها غير متطابقتين");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("الدولة مطلوبة")
            .MaximumLength(100).WithMessage("اسم الدولة طويل جداً");

        RuleFor(x => x.AcceptTerms)
            .Equal(true).WithMessage("يجب الموافقة على الشروط والأحكام");

        // الحقول الاختيارية
        RuleFor(x => x.TaxNumber)
            .MaximumLength(50).WithMessage("الرقم الضريبي طويل جداً")
            .When(x => !string.IsNullOrEmpty(x.TaxNumber));

        RuleFor(x => x.AboutMe)
            .MaximumLength(700).WithMessage("النبذة يجب ألا تتجاوز 700 حرف")
            .When(x => !string.IsNullOrEmpty(x.AboutMe));
    }
}
