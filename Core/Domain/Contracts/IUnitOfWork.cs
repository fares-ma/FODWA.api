namespace Domain.Contracts;

/// <summary>
/// واجهة وحدة العمل - تدير المعاملات
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// حفظ جميع التغييرات
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// بدء معاملة
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// تأكيد المعاملة
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// التراجع عن المعاملة
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
