namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO for forgot password request
/// </summary>
public record ForgotPasswordDto
{
    /// <summary>
    /// Email address
    /// </summary>
    public required string Email { get; init; }
}

/// <summary>
/// DTO for verification code validation
/// </summary>
public record VerifyCodeDto
{
    /// <summary>
    /// Email address
    /// </summary>
    public required string Email { get; init; }
    
    /// <summary>
    /// Verification code (4 digits)
    /// </summary>
    public required string Code { get; init; }
}

/// <summary>
/// DTO for password reset
/// </summary>
public record ResetPasswordDto
{
    /// <summary>
    /// Email address
    /// </summary>
    public required string Email { get; init; }
    
    /// <summary>
    /// Verification code
    /// </summary>
    public required string Code { get; init; }
    
    /// <summary>
    /// New password
    /// </summary>
    public required string NewPassword { get; init; }
    
    /// <summary>
    /// Confirm new password
    /// </summary>
    public required string ConfirmPassword { get; init; }
}

/// <summary>
/// Response for verification code operations
/// </summary>
public class VerificationCodeResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Seconds until code can be resent (0 = can resend now)
    /// </summary>
    public int ResendAvailableInSeconds { get; set; }
    
    /// <summary>
    /// When the code expires
    /// </summary>
    public DateTime? CodeExpiresAt { get; set; }
    
    /// <summary>
    /// Whether resend is currently allowed
    /// </summary>
    public bool CanResend => ResendAvailableInSeconds <= 0;
}
