using System.Linq.Expressions;

namespace Domain.Contracts;

/// <summary>
/// واجهة Repository العامة
/// </summary>
/// <typeparam name="TEntity">نوع الكيان</typeparam>
public interface IGenericRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// الحصول على كيان بواسطة المعرف
    /// </summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// الحصول على جميع الكيانات
    /// </summary>
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// البحث بشرط معين
    /// </summary>
    Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// الحصول على كيان واحد بشرط معين
    /// </summary>
    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// التحقق من وجود كيان بشرط معين
    /// </summary>
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// عدد الكيانات
    /// </summary>
    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// إضافة كيان جديد
    /// </summary>
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// إضافة مجموعة كيانات
    /// </summary>
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// تحديث كيان
    /// </summary>
    void Update(TEntity entity);
    
    /// <summary>
    /// تحديث مجموعة كيانات
    /// </summary>
    void UpdateRange(IEnumerable<TEntity> entities);
    
    /// <summary>
    /// حذف كيان
    /// </summary>
    void Remove(TEntity entity);
    
    /// <summary>
    /// حذف مجموعة كيانات
    /// </summary>
    void RemoveRange(IEnumerable<TEntity> entities);
}
