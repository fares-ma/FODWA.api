using Domain.Enums;

namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO لتسجيل مستخدم فردي
/// </summary>
public record RegisterIndividualDto
{
    #region Required Fields
    
    /// <summary>
    /// الاسم الكامل
    /// </summary>
    public required string FullName { get; init; }
    
    /// <summary>
    /// البريد الإلكتروني
    /// </summary>
    public required string Email { get; init; }
    
    /// <summary>
    /// رقم الهاتف
    /// </summary>
    public required string PhoneNumber { get; init; }
    
    /// <summary>
    /// كلمة المرور
    /// </summary>
    public required string Password { get; init; }
    
    /// <summary>
    /// تأكيد كلمة المرور
    /// </summary>
    public required string ConfirmPassword { get; init; }
    
    /// <summary>
    /// الدولة
    /// </summary>
    public required string Country { get; init; }
    
    /// <summary>
    /// الموافقة على الشروط والأحكام
    /// </summary>
    public required bool AcceptTerms { get; init; }
    
    #endregion

    #region Optional Fields
    
    /// <summary>
    /// المدينة
    /// </summary>
    public string? City { get; init; }
    
    /// <summary>
    /// الشارع
    /// </summary>
    public string? Street { get; init; }
    
    /// <summary>
    /// رقم المبنى
    /// </summary>
    public string? BuildingNumber { get; init; }
    
    /// <summary>
    /// رقم الشقة
    /// </summary>
    public string? ApartmentNumber { get; init; }
    
    /// <summary>
    /// الجنس
    /// </summary>
    public Gender? Gender { get; init; }
    
    /// <summary>
    /// تاريخ الميلاد
    /// </summary>
    public DateOnly? DateOfBirth { get; init; }
    
    /// <summary>
    /// الوظيفة العامة
    /// </summary>
    public string? GeneralJob { get; init; }
    
    /// <summary>
    /// التخصص
    /// </summary>
    public string? Specialization { get; init; }
    
    /// <summary>
    /// نبذة عن المستخدم
    /// </summary>
    public string? AboutMe { get; init; }
    
    /// <summary>
    /// قائمة معرفات المهارات
    /// </summary>
    public List<Guid>? SkillIds { get; init; }
    
    #endregion
}
