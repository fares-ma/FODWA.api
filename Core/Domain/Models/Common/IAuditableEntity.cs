namespace Domain.Models.Common;

/// <summary>
/// واجهة للكيانات القابلة للتدقيق
/// </summary>
public interface IAuditableEntity
{
    /// <summary>
    /// معرف المستخدم الذي أنشأ السجل
    /// </summary>
    string? CreatedBy { get; set; }
    
    /// <summary>
    /// معرف المستخدم الذي قام بآخر تحديث
    /// </summary>
    string? UpdatedBy { get; set; }
}
