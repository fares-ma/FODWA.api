using Domain.Models.Common;
using Domain.Models.Identity;

namespace Domain.Models.Lookups;

/// <summary>
/// جدول قطاعات الأعمال
/// </summary>
public class Sector : BaseEntity
{
    /// <summary>
    /// اسم القطاع بالعربي
    /// </summary>
    public string NameAr { get; set; } = string.Empty;
    
    /// <summary>
    /// اسم القطاع بالإنجليزي
    /// </summary>
    public string NameEn { get; set; } = string.Empty;
    
    /// <summary>
    /// وصف القطاع
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// أيقونة القطاع
    /// </summary>
    public string? IconUrl { get; set; }
    
    /// <summary>
    /// هل القطاع نشط
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// ترتيب العرض
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    #region Navigation Properties
    
    /// <summary>
    /// الشركات التابعة لهذا القطاع
    /// </summary>
    public virtual ICollection<CompanyUser> Companies { get; set; } = new List<CompanyUser>();
    
    #endregion
}
