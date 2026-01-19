using Services.Abstractions.DTOs.Auth;
using Services.Abstractions.DTOs.Common;

namespace Services.Abstractions.Interfaces;

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthService
{
    #region Registration
    
    /// <summary>
    /// Register a new individual user
    /// </summary>
    /// <param name="dto">Registration data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Registration result with Token</returns>
    Task<AuthResponseDto> RegisterIndividualAsync(
        RegisterIndividualDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Register a new company account
    /// </summary>
    /// <param name="dto">Registration data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Registration result with Token</returns>
    Task<AuthResponseDto> RegisterCompanyAsync(
        RegisterCompanyDto dto, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Login
    
    /// <summary>
    /// User login
    /// </summary>
    /// <param name="dto">Login data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Login result with Token</returns>
    Task<AuthResponseDto> LoginAsync(
        LoginDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// User logout
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ApiResponse> LogoutAsync(
        string userId, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Token Management
    
    /// <summary>
    /// Refresh access token using refresh token
    /// </summary>
    /// <param name="dto">Refresh data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>New token</returns>
    Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Revoke refresh token
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ApiResponse> RevokeRefreshTokenAsync(
        string userId, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Password Management
    
    /// <summary>
    /// Request password recovery (send verification code)
    /// </summary>
    /// <param name="dto">Request data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ApiResponse> ForgotPasswordAsync(
        ForgotPasswordDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Verify reset code
    /// </summary>
    /// <param name="dto">Verification data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ApiResponse> VerifyResetCodeAsync(
        VerifyCodeDto dto, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Reset password
    /// </summary>
    /// <param name="dto">Reset data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ApiResponse> ResetPasswordAsync(
        ResetPasswordDto dto, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Email Verification
    
    /// <summary>
    /// Send email verification code
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ApiResponse> SendEmailVerificationCodeAsync(
        string email, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Verify email
    /// </summary>
    /// <param name="dto">Verification data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ApiResponse> VerifyEmailAsync(
        VerifyCodeDto dto, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region Helpers
    
    /// <summary>
    /// Check if email exists
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<bool> IsEmailExistsAsync(
        string email, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Check if phone number exists
    /// </summary>
    /// <param name="phoneNumber">Phone number</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<bool> IsPhoneExistsAsync(
        string phoneNumber, 
        CancellationToken cancellationToken = default);
    
    #endregion

    #region External Authentication
    
    /// <summary>
    /// Authenticate with external provider (Google/Apple)
    /// </summary>
    /// <param name="dto">External auth data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication result with Token</returns>
    Task<AuthResponseDto> ExternalLoginAsync(
        ExternalAuthDto dto,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Continue as guest (limited access token)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest token</returns>
    Task<AuthResponseDto> ContinueAsGuestAsync(
        CancellationToken cancellationToken = default);
    
    #endregion
}
