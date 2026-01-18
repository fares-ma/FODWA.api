namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO لتسجيل الدخول
/// </summary>
public record LoginDto
{
    /// <summary>
    /// البريد الإلكتروني أو رقم الهاتف
    /// </summary>
    public required string EmailOrPhone { get; init; }
    
    /// <summary>
    /// كلمة المرور
    /// </summary>
    public required string Password { get; init; }
    
    /// <summary>
    /// تذكرني
    /// </summary>
    public bool RememberMe { get; init; } = false;
}
