using Domain.Models.Common;

namespace Domain.Models.Lookups;

/// <summary>
/// جدول المهارات
/// </summary>
public class Skill : BaseEntity
{
    /// <summary>
    /// اسم المهارة بالعربي
    /// </summary>
    public string NameAr { get; set; } = string.Empty;
    
    /// <summary>
    /// اسم المهارة بالإنجليزي
    /// </summary>
    public string NameEn { get; set; } = string.Empty;
    
    /// <summary>
    /// وصف المهارة
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// هل المهارة نشطة
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// ترتيب العرض
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    #region Navigation Properties
    
    /// <summary>
    /// المستخدمون الذين يمتلكون هذه المهارة
    /// </summary>
    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    
    #endregion
}
