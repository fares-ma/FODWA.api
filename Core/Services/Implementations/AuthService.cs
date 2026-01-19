using Domain.Contracts;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models.Identity;
using Domain.Models.Lookups;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Services.Abstractions.DTOs.Auth;
using Services.Abstractions.DTOs.Common;
using Services.Abstractions.Interfaces;
using Services.Configuration;
using Services.Helpers;
using System.Security.Claims;

namespace Services.Implementations;

/// <summary>
/// Authentication service implementation
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtTokenHelper _jwtTokenHelper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGenericRepository<Skill> _skillRepository;
    private readonly IGenericRepository<Service> _serviceRepository;
    private readonly IValidator<RegisterIndividualDto> _registerIndividualValidator;
    private readonly IValidator<RegisterCompanyDto> _registerCompanyValidator;
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly ILogger<AuthService> _logger;
    private readonly ExternalAuthSettings _externalAuthSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        JwtTokenHelper jwtTokenHelper,
        IUnitOfWork unitOfWork,
        IGenericRepository<Skill> skillRepository,
        IGenericRepository<Service> serviceRepository,
        IValidator<RegisterIndividualDto> registerIndividualValidator,
        IValidator<RegisterCompanyDto> registerCompanyValidator,
        IValidator<LoginDto> loginValidator,
        ILogger<AuthService> logger,
        IOptions<ExternalAuthSettings> externalAuthSettings)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenHelper = jwtTokenHelper;
        _unitOfWork = unitOfWork;
        _skillRepository = skillRepository;
        _serviceRepository = serviceRepository;
        _registerIndividualValidator = registerIndividualValidator;
        _registerCompanyValidator = registerCompanyValidator;
        _loginValidator = loginValidator;
        _logger = logger;
        _externalAuthSettings = externalAuthSettings.Value;
    }

    #region Registration

    /// <inheritdoc />
    public async Task<AuthResponseDto> RegisterIndividualAsync(
        RegisterIndividualDto dto,
        CancellationToken cancellationToken = default)
    {
        // Validate data
        var validationResult = await _registerIndividualValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid registration data",
                User = null
            };
        }

        // Check if user already exists
        if (await IsEmailExistsAsync(dto.Email, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Email is already in use"
            };
        }

        if (await IsPhoneExistsAsync(dto.PhoneNumber, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Phone number is already in use"
            };
        }

        // Create user
        var user = new IndividualUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Country = dto.Country,
            City = dto.City,
            Street = dto.Street,
            BuildingNumber = dto.BuildingNumber,
            ApartmentNumber = dto.ApartmentNumber,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,
            GeneralJob = dto.GeneralJob,
            Specialization = dto.Specialization,
            AboutMe = dto.AboutMe,
            ProfileImageUrl = dto.ProfileImageUrl,
            BannerImageUrl = dto.BannerImageUrl,
            AcceptedTerms = dto.AcceptTerms,
            TermsAcceptedAt = DateTime.UtcNow,
            UserType = UserType.Individual
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            _logger.LogWarning("Failed to create individual user: {Errors}", string.Join(", ", errors));
            
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Failed to create account: " + string.Join(", ", errors)
            };
        }

        // Add default role
        await _userManager.AddToRoleAsync(user, "User");

        // Add skills
        if (dto.SkillIds?.Any() == true)
        {
            await AddUserSkillsAsync(user.Id, dto.SkillIds, cancellationToken);
        }

        _logger.LogInformation("Individual user registered successfully: {Email}", dto.Email);

        // Generate token
        return await GenerateAuthResponseAsync(user);
    }

    /// <inheritdoc />
    public async Task<AuthResponseDto> RegisterCompanyAsync(
        RegisterCompanyDto dto,
        CancellationToken cancellationToken = default)
    {
        // Validate data
        var validationResult = await _registerCompanyValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid registration data"
            };
        }

        // Check if user already exists
        if (await IsEmailExistsAsync(dto.Email, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Email is already in use"
            };
        }

        if (await IsPhoneExistsAsync(dto.PhoneNumber, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Phone number is already in use"
            };
        }

        // Create company account
        var user = new CompanyUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Country = dto.Country,
            City = dto.City,
            Street = dto.Street,
            BuildingNumber = dto.BuildingNumber,
            ApartmentNumber = dto.ApartmentNumber,
            BusinessSectorId = dto.BusinessSectorId,
            TaxNumber = dto.TaxNumber,
            CommercialRegistrationNumber = dto.CommercialRegistrationNumber,
            AboutMe = dto.AboutMe,
            ProfileImageUrl = dto.ProfileImageUrl,
            BannerImageUrl = dto.BannerImageUrl,
            AcceptedTerms = dto.AcceptTerms,
            TermsAcceptedAt = DateTime.UtcNow,
            UserType = UserType.Company
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            _logger.LogWarning("Failed to create company user: {Errors}", string.Join(", ", errors));
            
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Failed to create account: " + string.Join(", ", errors)
            };
        }

        // Add default role
        await _userManager.AddToRoleAsync(user, "Company");

        // Add services
        if (dto.ServiceIds?.Any() == true)
        {
            await AddUserServicesAsync(user.Id, dto.ServiceIds, cancellationToken);
        }

        _logger.LogInformation("Company user registered successfully: {Email}", dto.Email);

        // Generate token
        return await GenerateAuthResponseAsync(user);
    }

    #endregion

    #region Login

    /// <inheritdoc />
    public async Task<AuthResponseDto> LoginAsync(
        LoginDto dto,
        CancellationToken cancellationToken = default)
    {
        // Validate data
        var validationResult = await _loginValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid login data"
            };
        }

        // Find user by email or phone number
        var user = await FindUserByEmailOrPhoneAsync(dto.EmailOrPhone);
        if (user == null)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid email or password"
            };
        }

        // Check if account is active
        if (!user.IsActive)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Account is disabled. Please contact support"
            };
        }

        // Verify password
        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        
        if (result.IsLockedOut)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Account is temporarily locked. Please try again later"
            };
        }

        if (!result.Succeeded)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid email or password"
            };
        }

        // Update last login time
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("User logged in successfully: {Email}", user.Email);

        // Generate token
        return await GenerateAuthResponseAsync(user);
    }

    /// <inheritdoc />
    public async Task<ApiResponse> LogoutAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return ApiResponse.Failure("User not found");
        }

        // Revoke refresh token
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("User logged out: {UserId}", userId);

        return ApiResponse.Success("Logged out successfully");
    }

    #endregion

    #region Token Management

    /// <inheritdoc />
    public async Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenDto dto,
        CancellationToken cancellationToken = default)
    {
        // استخراج Claims من Token القديم
        var principal = _jwtTokenHelper.GetPrincipalFromExpiredToken(dto.AccessToken);
        if (principal == null)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid token"
            };
        }

        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid token"
            };
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || 
            user.RefreshToken != dto.RefreshToken || 
            user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid or expired refresh token"
            };
        }

        // Generate new token
        return await GenerateAuthResponseAsync(user);
    }

    /// <inheritdoc />
    public async Task<ApiResponse> RevokeRefreshTokenAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return ApiResponse.Failure("User not found");
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);

        return ApiResponse.Success("Refresh token revoked successfully");
    }

    #endregion

    #region Password Management

    /// <inheritdoc />
    public async Task<ApiResponse> ForgotPasswordAsync(
        ForgotPasswordDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            // Return success for security reasons (don't reveal if account exists)
            return ApiResponse.Success("If the email is registered, you will receive a message");
        }

        // Check if there's an existing code and if resend is allowed
        var lastSentStr = await _userManager.GetAuthenticationTokenAsync(
            user,
            "PasswordReset",
            "LastSentAt");
        
        if (!string.IsNullOrEmpty(lastSentStr))
        {
            var lastSent = DateTime.Parse(lastSentStr);
            var resendCooldown = TimeSpan.FromSeconds(120); // 2 minutes cooldown
            var timeSinceLast = DateTime.UtcNow - lastSent;
            
            if (timeSinceLast < resendCooldown)
            {
                var remainingSeconds = (int)(resendCooldown - timeSinceLast).TotalSeconds;
                return new ApiResponse
                {
                    IsSuccess = false,
                    Message = $"Please wait {remainingSeconds} seconds before requesting a new code",
                    Data = new VerificationCodeResponse
                    {
                        IsSuccess = false,
                        Message = $"Please wait {remainingSeconds} seconds",
                        ResendAvailableInSeconds = remainingSeconds
                    }
                };
            }
        }

        // Generate verification code (4 digits)
        var code = new Random().Next(1000, 9999).ToString();
        var expiresAt = DateTime.UtcNow.AddMinutes(5);
        
        // Save code in token
        await _userManager.SetAuthenticationTokenAsync(
            user, 
            "PasswordReset", 
            "Code", 
            code);
        
        // Save expiry time (5 minutes)
        await _userManager.SetAuthenticationTokenAsync(
            user, 
            "PasswordReset", 
            "ExpiresAt", 
            expiresAt.ToString("O"));
        
        // Save last sent time
        await _userManager.SetAuthenticationTokenAsync(
            user,
            "PasswordReset",
            "LastSentAt",
            DateTime.UtcNow.ToString("O"));

        // TODO: Send code via email
        _logger.LogInformation("Password reset code generated for: {Email}, Code: {Code}", dto.Email, code);

        return new ApiResponse
        {
            IsSuccess = true,
            Message = "Verification code sent to your email",
            Data = new VerificationCodeResponse
            {
                IsSuccess = true,
                Message = "Verification code sent to your email",
                ResendAvailableInSeconds = 120, // 2 minutes
                CodeExpiresAt = expiresAt
            }
        };
    }

    /// <inheritdoc />
    public async Task<ApiResponse> VerifyResetCodeAsync(
        VerifyCodeDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse.Failure("Invalid verification code");
        }

        var savedCode = await _userManager.GetAuthenticationTokenAsync(
            user, 
            "PasswordReset", 
            "Code");
        
        var expiresAtStr = await _userManager.GetAuthenticationTokenAsync(
            user, 
            "PasswordReset", 
            "ExpiresAt");

        if (string.IsNullOrEmpty(savedCode) || 
            string.IsNullOrEmpty(expiresAtStr) ||
            savedCode != dto.Code)
        {
            return ApiResponse.Failure("Invalid verification code");
        }

        if (DateTime.Parse(expiresAtStr) < DateTime.UtcNow)
        {
            return ApiResponse.Failure("Verification code has expired");
        }

        return ApiResponse.Success("Verification code is valid");
    }

    /// <inheritdoc />
    public async Task<ApiResponse> ResetPasswordAsync(
        ResetPasswordDto dto,
        CancellationToken cancellationToken = default)
    {
        // التحقق من الرمز أولاً
        var verifyResult = await VerifyResetCodeAsync(
            new VerifyCodeDto { Email = dto.Email, Code = dto.Code }, 
            cancellationToken);
        
        if (!verifyResult.IsSuccess)
        {
            return verifyResult;
        }

        if (dto.NewPassword != dto.ConfirmPassword)
        {
            return ApiResponse.Failure("Password and confirmation do not match");
        }

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse.Failure("Error resetting password");
        }

        // Reset password
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return ApiResponse.Failure("Failed to reset password", errors);
        }

        // Remove verification codes
        await _userManager.RemoveAuthenticationTokenAsync(user, "PasswordReset", "Code");
        await _userManager.RemoveAuthenticationTokenAsync(user, "PasswordReset", "ExpiresAt");

        _logger.LogInformation("Password reset successfully for: {Email}", dto.Email);

        return ApiResponse.Success("Password updated successfully");
    }

    #endregion

    #region Email Verification

    /// <inheritdoc />
    public async Task<ApiResponse> SendEmailVerificationCodeAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return ApiResponse.Failure("User not found");
        }

        if (user.EmailConfirmed)
        {
            return ApiResponse.Success("Email is already confirmed");
        }

        // Generate verification code
        var code = new Random().Next(1000, 9999).ToString();
        
        await _userManager.SetAuthenticationTokenAsync(
            user, 
            "EmailVerification", 
            "Code", 
            code);
        
        await _userManager.SetAuthenticationTokenAsync(
            user, 
            "EmailVerification", 
            "ExpiresAt", 
            DateTime.UtcNow.AddMinutes(5).ToString("O"));

        // TODO: Send code via email
        _logger.LogInformation("Email verification code generated for: {Email}, Code: {Code}", email, code);

        return ApiResponse.Success("Verification code sent to your email");
    }

    /// <inheritdoc />
    public async Task<ApiResponse> VerifyEmailAsync(
        VerifyCodeDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse.Failure("Invalid verification code");
        }

        var savedCode = await _userManager.GetAuthenticationTokenAsync(
            user, 
            "EmailVerification", 
            "Code");
        
        var expiresAtStr = await _userManager.GetAuthenticationTokenAsync(
            user, 
            "EmailVerification", 
            "ExpiresAt");

        if (string.IsNullOrEmpty(savedCode) || 
            string.IsNullOrEmpty(expiresAtStr) ||
            savedCode != dto.Code)
        {
            return ApiResponse.Failure("Invalid verification code");
        }

        if (DateTime.Parse(expiresAtStr) < DateTime.UtcNow)
        {
            return ApiResponse.Failure("Verification code has expired");
        }

        // Confirm email
        user.EmailConfirmed = true;
        user.IsVerified = true;
        await _userManager.UpdateAsync(user);

        // Remove verification codes
        await _userManager.RemoveAuthenticationTokenAsync(user, "EmailVerification", "Code");
        await _userManager.RemoveAuthenticationTokenAsync(user, "EmailVerification", "ExpiresAt");

        _logger.LogInformation("Email verified successfully for: {Email}", dto.Email);

        return ApiResponse.Success("Email confirmed successfully");
    }

    #endregion

    #region Helpers

    /// <inheritdoc />
    public async Task<bool> IsEmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _userManager.FindByEmailAsync(email) != null;
    }

    /// <inheritdoc />
    public async Task<bool> IsPhoneExistsAsync(
        string phoneNumber,
        CancellationToken cancellationToken = default)
    {
        return await _userManager.Users
            .AnyAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);
    }

    private async Task<ApplicationUser?> FindUserByEmailOrPhoneAsync(string emailOrPhone)
    {
        // Try to find by email
        var user = await _userManager.FindByEmailAsync(emailOrPhone);
        if (user != null) return user;

        // Find by phone number
        return await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == emailOrPhone);
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(ApplicationUser user)
    {
        // Generate Access Token
        var (accessToken, expiresAt) = await _jwtTokenHelper.GenerateAccessTokenAsync(user);
        
        // Generate Refresh Token
        var (refreshToken, refreshExpiresAt) = _jwtTokenHelper.GenerateRefreshToken();
        
        // Save Refresh Token
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = refreshExpiresAt;
        await _userManager.UpdateAsync(user);

        // Get roles
        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponseDto
        {
            IsSuccess = true,
            Message = "Operation completed successfully",
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = new UserInfoDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                ProfileImageUrl = user.ProfileImageUrl,
                UserType = user.UserType,
                IsVerified = user.IsVerified,
                Roles = roles.ToList()
            }
        };
    }

    private async Task AddUserSkillsAsync(
        string userId, 
        List<Guid> skillIds, 
        CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .OfType<IndividualUser>()
            .Include(u => u.UserSkills)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null) return;

        foreach (var skillId in skillIds)
        {
            var skillExists = await _skillRepository.AnyAsync(s => s.Id == skillId, cancellationToken);
            if (skillExists)
            {
                user.UserSkills.Add(new UserSkill
                {
                    UserId = userId,
                    SkillId = skillId
                });
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task AddUserServicesAsync(
        string userId, 
        List<Guid> serviceIds, 
        CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .OfType<CompanyUser>()
            .Include(u => u.UserServices)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null) return;

        foreach (var serviceId in serviceIds)
        {
            var serviceExists = await _serviceRepository.AnyAsync(s => s.Id == serviceId, cancellationToken);
            if (serviceExists)
            {
                user.UserServices.Add(new UserService
                {
                    UserId = userId,
                    ServiceId = serviceId
                });
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region External Authentication

    /// <inheritdoc />
    public async Task<AuthResponseDto> ExternalLoginAsync(
        ExternalAuthDto dto,
        CancellationToken cancellationToken = default)
    {
        // Validate the token and extract user info
        var externalUser = await ValidateExternalTokenAsync(dto);
        if (externalUser == null)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid external authentication token"
            };
        }

        // Check if user already exists with this email
        var existingUser = await _userManager.FindByEmailAsync(externalUser.Email);
        
        if (existingUser != null)
        {
            // User exists - check if linked to this provider
            var loginInfo = await _userManager.GetLoginsAsync(existingUser);
            var providerLogin = loginInfo.FirstOrDefault(l => 
                l.LoginProvider == dto.Provider && l.ProviderKey == externalUser.ProviderId);
            
            if (providerLogin == null)
            {
                // Link the provider to existing account
                var addLoginResult = await _userManager.AddLoginAsync(existingUser, 
                    new Microsoft.AspNetCore.Identity.UserLoginInfo(
                        dto.Provider, 
                        externalUser.ProviderId, 
                        dto.Provider));
                
                if (!addLoginResult.Succeeded)
                {
                    _logger.LogWarning("Failed to link {Provider} to existing account: {Email}", 
                        dto.Provider, externalUser.Email);
                }
            }

            // Update last login
            existingUser.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(existingUser);

            return await GenerateAuthResponseAsync(existingUser);
        }

        // Create new user
        var newUser = new IndividualUser
        {
            FullName = externalUser.FullName ?? externalUser.Email.Split('@')[0],
            Email = externalUser.Email,
            UserName = externalUser.Email,
            EmailConfirmed = externalUser.EmailVerified,
            IsVerified = externalUser.EmailVerified,
            ProfileImageUrl = externalUser.ProfileImageUrl,
            AcceptedTerms = true,
            TermsAcceptedAt = DateTime.UtcNow,
            UserType = UserType.Individual
        };

        var createResult = await _userManager.CreateAsync(newUser);
        if (!createResult.Succeeded)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Failed to create account: " + string.Join(", ", createResult.Errors.Select(e => e.Description))
            };
        }

        // Add external login
        await _userManager.AddLoginAsync(newUser, 
            new Microsoft.AspNetCore.Identity.UserLoginInfo(
                dto.Provider, 
                externalUser.ProviderId, 
                dto.Provider));

        // Add default role
        await _userManager.AddToRoleAsync(newUser, "User");

        _logger.LogInformation("New user registered via {Provider}: {Email}", dto.Provider, externalUser.Email);

        return await GenerateAuthResponseAsync(newUser);
    }

    private async Task<ExternalUserInfo?> ValidateExternalTokenAsync(ExternalAuthDto dto)
    {
        try
        {
            if (dto.Provider.Equals("Google", StringComparison.OrdinalIgnoreCase))
            {
                return await ValidateGoogleTokenAsync(dto.IdToken);
            }
            else if (dto.Provider.Equals("Apple", StringComparison.OrdinalIgnoreCase))
            {
                return await ValidateAppleTokenAsync(dto.IdToken);
            }
            
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to validate {Provider} token", dto.Provider);
            return null;
        }
    }

    private async Task<ExternalUserInfo?> ValidateGoogleTokenAsync(string idToken)
    {
        using var httpClient = new HttpClient();
        var response = await httpClient.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={idToken}");
        
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Google token validation failed: {StatusCode}", response.StatusCode);
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        var tokenInfo = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(json);
        
        if (tokenInfo == null)
            return null;

        // Verify the token was issued for our app (Client ID verification)
        var audience = tokenInfo.TryGetValue("aud", out var aud) ? aud.ToString() : null;
        var validClientIds = _externalAuthSettings.Google.GetAllClientIds().ToList();
        
        if (validClientIds.Any() && !string.IsNullOrEmpty(validClientIds.First()) 
            && !validClientIds.First().StartsWith("YOUR_"))
        {
            // Only validate if we have configured client IDs
            if (string.IsNullOrEmpty(audience) || !validClientIds.Contains(audience))
            {
                _logger.LogWarning("Google token audience mismatch. Expected one of: {Expected}, Got: {Actual}", 
                    string.Join(", ", validClientIds), audience);
                return null;
            }
        }
        else
        {
            _logger.LogWarning("Google Client IDs not configured. Skipping audience validation. " +
                "Please configure Authentication:Google:ClientId in appsettings.json");
        }

        return new ExternalUserInfo
        {
            ProviderId = tokenInfo.TryGetValue("sub", out var sub) ? sub.ToString()! : string.Empty,
            Email = tokenInfo.TryGetValue("email", out var email) ? email.ToString()! : string.Empty,
            FullName = tokenInfo.TryGetValue("name", out var name) ? name.ToString() : null,
            FirstName = tokenInfo.TryGetValue("given_name", out var givenName) ? givenName.ToString() : null,
            LastName = tokenInfo.TryGetValue("family_name", out var familyName) ? familyName.ToString() : null,
            ProfileImageUrl = tokenInfo.TryGetValue("picture", out var picture) ? picture.ToString() : null,
            EmailVerified = tokenInfo.TryGetValue("email_verified", out var verified) && 
                           verified.ToString()?.Equals("true", StringComparison.OrdinalIgnoreCase) == true
        };
    }

    private async Task<ExternalUserInfo?> ValidateAppleTokenAsync(string idToken)
    {
        // Check if Apple Sign In is enabled
        if (!_externalAuthSettings.Apple.Enabled)
        {
            _logger.LogWarning("Apple Sign In is not enabled. Set Authentication:Apple:Enabled to true in appsettings.json");
            return null;
        }

        // Decode JWT without validation (Apple's public keys should be used in production)
        var parts = idToken.Split('.');
        if (parts.Length != 3)
            return null;

        try
        {
            var payload = parts[1];
            // Add padding if needed
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var jsonBytes = Convert.FromBase64String(payload.Replace('-', '+').Replace('_', '/'));
            var json = System.Text.Encoding.UTF8.GetString(jsonBytes);
            var tokenInfo = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(json);
            
            if (tokenInfo == null)
                return null;

            // Verify audience matches our client ID
            var audience = tokenInfo.TryGetValue("aud", out var aud) ? aud.ToString() : null;
            if (!string.IsNullOrEmpty(_externalAuthSettings.Apple.ClientId) && 
                !_externalAuthSettings.Apple.ClientId.StartsWith("YOUR_"))
            {
                if (audience != _externalAuthSettings.Apple.ClientId)
                {
                    _logger.LogWarning("Apple token audience mismatch. Expected: {Expected}, Got: {Actual}", 
                        _externalAuthSettings.Apple.ClientId, audience);
                    return null;
                }
            }

            return new ExternalUserInfo
            {
                ProviderId = tokenInfo.TryGetValue("sub", out var sub) ? sub.ToString()! : string.Empty,
                Email = tokenInfo.TryGetValue("email", out var email) ? email.ToString()! : string.Empty,
                EmailVerified = tokenInfo.TryGetValue("email_verified", out var verified) && 
                               verified.ToString()?.Equals("true", StringComparison.OrdinalIgnoreCase) == true
            };
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc />
    public Task<AuthResponseDto> ContinueAsGuestAsync(
        CancellationToken cancellationToken = default)
    {
        var (token, expiresAt) = _jwtTokenHelper.GenerateGuestToken();

        _logger.LogInformation("Guest token generated");

        return Task.FromResult(new AuthResponseDto
        {
            IsSuccess = true,
            Message = "Guest access granted",
            AccessToken = token,
            ExpiresAt = expiresAt,
            User = new UserInfoDto
            {
                Id = "guest",
                FullName = "Guest",
                Email = string.Empty,
                UserType = 0,
                IsVerified = false,
                Roles = new List<string> { "Guest" }
            }
        });
    }

    #endregion
}
