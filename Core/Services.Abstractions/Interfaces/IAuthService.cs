using Services.Abstractions.DTOs.Auth;
using Services.Abstractions.DTOs.Common;

namespace Services.Abstractions.Interfaces;

/// <summary>
/// واجهة خدمة المصادقة
/// </summary>
public interface IAuthService
{
    #region Registration
    
    /// <summary>
    /// تسجيل مستخدم فردي جديد
    /// </summary>
    /// <param name="dto">بيانات التسجيل</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة التسجيل مع Token</returns>
    Task<AuthResponseDto> RegisterIndividualAsync(
        RegisterIndividualDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// تسجيل حساب شركة جديد
    /// </summary>
    /// <param name="dto">بيانات التسجيل</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة التسجيل مع Token</returns>
    Task<AuthResponseDto> RegisterCompanyAsync(
        RegisterCompanyDto dto, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Login
    
    /// <summary>
    /// تسجيل الدخول
    /// </summary>
    /// <param name="dto">بيانات الدخول</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة تسجيل الدخول مع Token</returns>
    Task<AuthResponseDto> LoginAsync(
        LoginDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// تسجيل الخروج
    /// </summary>
    /// <param name="userId">معرف المستخدم</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<ApiResponse> LogoutAsync(
        string userId, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Token Management
    
    /// <summary>
    /// تجديد Access Token باستخدام Refresh Token
    /// </summary>
    /// <param name="dto">بيانات التجديد</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>Token جديد</returns>
    Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// إلغاء Refresh Token
    /// </summary>
    /// <param name="userId">معرف المستخدم</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<ApiResponse> RevokeRefreshTokenAsync(
        string userId, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Password Management
    
    /// <summary>
    /// طلب استعادة كلمة المرور (إرسال رمز التحقق)
    /// </summary>
    /// <param name="dto">بيانات الطلب</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<ApiResponse> ForgotPasswordAsync(
        ForgotPasswordDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// التحقق من رمز الاستعادة
    /// </summary>
    /// <param name="dto">بيانات التحقق</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<ApiResponse> VerifyResetCodeAsync(
        VerifyCodeDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// إعادة تعيين كلمة المرور
    /// </summary>
    /// <param name="dto">بيانات إعادة التعيين</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<ApiResponse> ResetPasswordAsync(
        ResetPasswordDto dto, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Email Verification
    
    /// <summary>
    /// إرسال رمز تأكيد البريد الإلكتروني
    /// </summary>
    /// <param name="email">البريد الإلكتروني</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<ApiResponse> SendEmailVerificationCodeAsync(
        string email, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// التحقق من البريد الإلكتروني
    /// </summary>
    /// <param name="dto">بيانات التحقق</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<ApiResponse> VerifyEmailAsync(
        VerifyCodeDto dto, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Helpers
    
    /// <summary>
    /// التحقق من وجود بريد إلكتروني
    /// </summary>
    /// <param name="email">البريد الإلكتروني</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<bool> IsEmailExistsAsync(
        string email, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// التحقق من وجود رقم هاتف
    /// </summary>
    /// <param name="phoneNumber">رقم الهاتف</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    Task<bool> IsPhoneExistsAsync(
        string phoneNumber, 
        CancellationToken cancellationToken = default);
    
    #endregion
}
