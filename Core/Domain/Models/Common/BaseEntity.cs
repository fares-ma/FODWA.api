namespace Domain.Models.Common;

/// <summary>
/// الكيان الأساسي - يحتوي على الخصائص المشتركة لجميع الكيانات
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// المعرف الفريد
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// تاريخ الإنشاء
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// تاريخ آخر تحديث
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    /// <summary>
    /// هل تم الحذف (Soft Delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    /// <summary>
    /// تاريخ الحذف
    /// </summary>
    public DateTime? DeletedAt { get; set; }
}
