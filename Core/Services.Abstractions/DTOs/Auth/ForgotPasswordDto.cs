namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO لطلب استعادة كلمة المرور
/// </summary>
public record ForgotPasswordDto
{
    /// <summary>
    /// البريد الإلكتروني
    /// </summary>
    public required string Email { get; init; }
}

/// <summary>
/// DTO للتحقق من رمز الاستعادة
/// </summary>
public record VerifyCodeDto
{
    /// <summary>
    /// البريد الإلكتروني
    /// </summary>
    public required string Email { get; init; }
    
    /// <summary>
    /// رمز التحقق (4 أرقام)
    /// </summary>
    public required string Code { get; init; }
}

/// <summary>
/// DTO لإعادة تعيين كلمة المرور
/// </summary>
public record ResetPasswordDto
{
    /// <summary>
    /// البريد الإلكتروني
    /// </summary>
    public required string Email { get; init; }
    
    /// <summary>
    /// رمز التحقق
    /// </summary>
    public required string Code { get; init; }
    
    /// <summary>
    /// كلمة المرور الجديدة
    /// </summary>
    public required string NewPassword { get; init; }
    
    /// <summary>
    /// تأكيد كلمة المرور الجديدة
    /// </summary>
    public required string ConfirmPassword { get; init; }
}
