using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstractions.DTOs.Auth;
using Services.Abstractions.DTOs.Common;
using Services.Abstractions.Interfaces;
using System.Security.Claims;

namespace FODWA.api.Controllers;

/// <summary>
/// متحكم المصادقة - تسجيل الدخول والتسجيل وإدارة كلمة المرور
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    #region Registration

    /// <summary>
    /// تسجيل مستخدم فردي جديد
    /// </summary>
    /// <param name="dto">بيانات التسجيل</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة التسجيل مع Token</returns>
    [HttpPost("register/individual")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterIndividual(
        [FromBody] RegisterIndividualDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterIndividualAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// تسجيل حساب شركة جديد
    /// </summary>
    /// <param name="dto">بيانات التسجيل</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة التسجيل مع Token</returns>
    [HttpPost("register/company")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterCompany(
        [FromBody] RegisterCompanyDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterCompanyAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    #endregion

    #region Login

    /// <summary>
    /// تسجيل الدخول
    /// </summary>
    /// <param name="dto">بيانات تسجيل الدخول</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>Token ومعلومات المستخدم</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return Unauthorized(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// تسجيل الخروج
    /// </summary>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة العملية</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }
        
        var result = await _authService.LogoutAsync(userId, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region Token Management

    /// <summary>
    /// تجديد Access Token
    /// </summary>
    /// <param name="dto">بيانات التجديد</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>Token جديد</returns>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RefreshTokenAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// إلغاء Refresh Token
    /// </summary>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة العملية</returns>
    [HttpPost("revoke-token")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RevokeToken(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }
        
        var result = await _authService.RevokeRefreshTokenAsync(userId, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region Password Management

    /// <summary>
    /// طلب استعادة كلمة المرور
    /// </summary>
    /// <param name="dto">البريد الإلكتروني</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة العملية</returns>
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.ForgotPasswordAsync(dto, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// التحقق من رمز الاستعادة
    /// </summary>
    /// <param name="dto">بيانات التحقق</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة التحقق</returns>
    [HttpPost("verify-reset-code")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyResetCode(
        [FromBody] VerifyCodeDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.VerifyResetCodeAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// إعادة تعيين كلمة المرور
    /// </summary>
    /// <param name="dto">بيانات إعادة التعيين</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة العملية</returns>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.ResetPasswordAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    #endregion

    #region Email Verification

    /// <summary>
    /// إرسال رمز تأكيد البريد الإلكتروني
    /// </summary>
    /// <param name="email">البريد الإلكتروني</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة العملية</returns>
    [HttpPost("send-verification-code")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> SendVerificationCode(
        [FromQuery] string email,
        CancellationToken cancellationToken)
    {
        var result = await _authService.SendEmailVerificationCodeAsync(email, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// التحقق من البريد الإلكتروني
    /// </summary>
    /// <param name="dto">بيانات التحقق</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة التحقق</returns>
    [HttpPost("verify-email")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail(
        [FromBody] VerifyCodeDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.VerifyEmailAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    #endregion

    #region Utilities

    /// <summary>
    /// التحقق من توفر البريد الإلكتروني
    /// </summary>
    /// <param name="email">البريد الإلكتروني</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>هل البريد متاح</returns>
    [HttpGet("check-email")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckEmailAvailability(
        [FromQuery] string email,
        CancellationToken cancellationToken)
    {
        var exists = await _authService.IsEmailExistsAsync(email, cancellationToken);
        
        return Ok(new
        {
            IsAvailable = !exists,
            Message = exists ? "البريد الإلكتروني مستخدم بالفعل" : "البريد الإلكتروني متاح"
        });
    }

    /// <summary>
    /// التحقق من توفر رقم الهاتف
    /// </summary>
    /// <param name="phoneNumber">رقم الهاتف</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>هل الرقم متاح</returns>
    [HttpGet("check-phone")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckPhoneAvailability(
        [FromQuery] string phoneNumber,
        CancellationToken cancellationToken)
    {
        var exists = await _authService.IsPhoneExistsAsync(phoneNumber, cancellationToken);
        
        return Ok(new
        {
            IsAvailable = !exists,
            Message = exists ? "رقم الهاتف مستخدم بالفعل" : "رقم الهاتف متاح"
        });
    }

    /// <summary>
    /// الحصول على معلومات المستخدم الحالي
    /// </summary>
    /// <returns>معلومات المستخدم</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var name = User.FindFirst(ClaimTypes.Name)?.Value;
        var userType = User.FindFirst("user_type")?.Value;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        
        return Ok(new
        {
            Id = userId,
            Email = email,
            Name = name,
            UserType = userType,
            Roles = roles
        });
    }

    #endregion

    #region External Authentication

    /// <summary>
    /// تسجيل الدخول باستخدام Google
    /// </summary>
    /// <param name="dto">بيانات مصادقة Google</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة تسجيل الدخول</returns>
    [HttpPost("external/google")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GoogleLogin(
        [FromBody] ExternalAuthDto dto,
        CancellationToken cancellationToken)
    {
        dto = dto with { Provider = "Google" };
        var result = await _authService.ExternalLoginAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// تسجيل الدخول باستخدام Apple
    /// </summary>
    /// <param name="dto">بيانات مصادقة Apple</param>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>نتيجة تسجيل الدخول</returns>
    [HttpPost("external/apple")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AppleLogin(
        [FromBody] ExternalAuthDto dto,
        CancellationToken cancellationToken)
    {
        dto = dto with { Provider = "Apple" };
        var result = await _authService.ExternalLoginAsync(dto, cancellationToken);
        
        if (!result.IsSuccess)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// الدخول كضيف (صلاحيات محدودة)
    /// </summary>
    /// <param name="cancellationToken">رمز الإلغاء</param>
    /// <returns>Token للضيف</returns>
    [HttpPost("guest")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ContinueAsGuest(CancellationToken cancellationToken)
    {
        var result = await _authService.ContinueAsGuestAsync(cancellationToken);
        return Ok(result);
    }

    #endregion
}
