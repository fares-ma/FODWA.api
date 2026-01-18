using Domain.Enums;

namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO للاستجابة بعد المصادقة
/// </summary>
public record AuthResponseDto
{
    /// <summary>
    /// هل العملية ناجحة
    /// </summary>
    public bool IsSuccess { get; init; }
    
    /// <summary>
    /// رسالة النتيجة
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// JWT Access Token
    /// </summary>
    public string? AccessToken { get; init; }
    
    /// <summary>
    /// Refresh Token
    /// </summary>
    public string? RefreshToken { get; init; }
    
    /// <summary>
    /// تاريخ انتهاء صلاحية Token
    /// </summary>
    public DateTime? ExpiresAt { get; init; }
    
    /// <summary>
    /// بيانات المستخدم
    /// </summary>
    public UserInfoDto? User { get; init; }
}

/// <summary>
/// DTO لمعلومات المستخدم الأساسية
/// </summary>
public record UserInfoDto
{
    /// <summary>
    /// معرف المستخدم
    /// </summary>
    public string Id { get; init; } = string.Empty;
    
    /// <summary>
    /// الاسم الكامل
    /// </summary>
    public string FullName { get; init; } = string.Empty;
    
    /// <summary>
    /// البريد الإلكتروني
    /// </summary>
    public string Email { get; init; } = string.Empty;
    
    /// <summary>
    /// رقم الهاتف
    /// </summary>
    public string? PhoneNumber { get; init; }
    
    /// <summary>
    /// صورة الملف الشخصي
    /// </summary>
    public string? ProfileImageUrl { get; init; }
    
    /// <summary>
    /// نوع الحساب
    /// </summary>
    public UserType UserType { get; init; }
    
    /// <summary>
    /// هل تم التحقق من الحساب
    /// </summary>
    public bool IsVerified { get; init; }
    
    /// <summary>
    /// الأدوار
    /// </summary>
    public List<string> Roles { get; init; } = new();
}
