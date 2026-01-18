using Domain.Models.Identity;

namespace Domain.Models.Lookups;

/// <summary>
/// جدول الربط بين الشركات والخدمات (Many-to-Many)
/// </summary>
public class UserService
{
    /// <summary>
    /// معرف الشركة
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// الشركة
    /// </summary>
    public virtual CompanyUser User { get; set; } = null!;
    
    /// <summary>
    /// معرف الخدمة
    /// </summary>
    public Guid ServiceId { get; set; }
    
    /// <summary>
    /// الخدمة
    /// </summary>
    public virtual Service Service { get; set; } = null!;
    
    /// <summary>
    /// وصف إضافي للخدمة المقدمة
    /// </summary>
    public string? CustomDescription { get; set; }
    
    /// <summary>
    /// هل الخدمة متاحة حالياً
    /// </summary>
    public bool IsAvailable { get; set; } = true;
    
    /// <summary>
    /// تاريخ الإضافة
    /// </summary>
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
