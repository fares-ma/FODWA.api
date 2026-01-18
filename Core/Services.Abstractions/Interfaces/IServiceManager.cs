namespace Services.Abstractions.Interfaces;

/// <summary>
/// واجهة مدير الخدمات - نقطة الوصول الموحدة لجميع الخدمات
/// </summary>
public interface IServiceManager
{
    /// <summary>
    /// خدمة المصادقة
    /// </summary>
    IAuthService AuthService { get; }
}
