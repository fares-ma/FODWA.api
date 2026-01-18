using Domain.Models.Common;

namespace Domain.Models.Lookups;

/// <summary>
/// جدول الخدمات
/// </summary>
public class Service : BaseEntity
{
    /// <summary>
    /// اسم الخدمة بالعربي
    /// </summary>
    public string NameAr { get; set; } = string.Empty;
    
    /// <summary>
    /// اسم الخدمة بالإنجليزي
    /// </summary>
    public string NameEn { get; set; } = string.Empty;
    
    /// <summary>
    /// وصف الخدمة
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// أيقونة الخدمة
    /// </summary>
    public string? IconUrl { get; set; }
    
    /// <summary>
    /// هل الخدمة نشطة
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// ترتيب العرض
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    #region Navigation Properties
    
    /// <summary>
    /// الشركات التي تقدم هذه الخدمة
    /// </summary>
    public virtual ICollection<UserService> UserServices { get; set; } = new List<UserService>();
    
    #endregion
}
