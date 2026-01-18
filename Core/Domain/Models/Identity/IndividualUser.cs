using Domain.Enums;
using Domain.Models.Lookups;

namespace Domain.Models.Identity;

/// <summary>
/// المستخدم الفردي/الشخصي
/// يحتوي على خصائص خاصة بالأفراد مثل الجنس وتاريخ الميلاد والمهارات
/// </summary>
public class IndividualUser : ApplicationUser
{
    public IndividualUser()
    {
        UserType = UserType.Individual;
    }

    #region Personal Details
    
    /// <summary>
    /// الجنس
    /// </summary>
    public Gender? Gender { get; set; }
    
    /// <summary>
    /// تاريخ الميلاد
    /// </summary>
    public DateOnly? DateOfBirth { get; set; }
    
    /// <summary>
    /// العمر (محسوب)
    /// </summary>
    public int? Age => DateOfBirth.HasValue 
        ? DateTime.Today.Year - DateOfBirth.Value.Year - 
          (DateTime.Today.DayOfYear < DateOfBirth.Value.DayOfYear ? 1 : 0)
        : null;
    
    #endregion

    #region Professional Information
    
    /// <summary>
    /// الوظيفة العامة
    /// </summary>
    public string? GeneralJob { get; set; }
    
    /// <summary>
    /// التخصص
    /// </summary>
    public string? Specialization { get; set; }
    
    #endregion

    #region Navigation Properties
    
    /// <summary>
    /// مهارات المستخدم
    /// </summary>
    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    
    #endregion
}
