using FluentValidation;
using Services.Abstractions.DTOs.Auth;

namespace Services.Validators.Auth;

/// <summary>
/// مدقق بيانات تسجيل المستخدم الفردي
/// </summary>
public class RegisterIndividualValidator : AbstractValidator<RegisterIndividualDto>
{
    public RegisterIndividualValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("الاسم الكامل مطلوب")
            .MinimumLength(3).WithMessage("الاسم يجب أن يكون 3 أحرف على الأقل")
            .MaximumLength(200).WithMessage("الاسم يجب ألا يتجاوز 200 حرف");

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
        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("اسم المدينة طويل جداً")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.AboutMe)
            .MaximumLength(700).WithMessage("النبذة يجب ألا تتجاوز 700 حرف")
            .When(x => !string.IsNullOrEmpty(x.AboutMe));

        RuleFor(x => x.DateOfBirth)
            .Must(BeAValidAge).WithMessage("العمر يجب أن يكون بين 13 و 120 سنة")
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
