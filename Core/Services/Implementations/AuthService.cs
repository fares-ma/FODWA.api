using Domain.Contracts;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models.Identity;
using Domain.Models.Lookups;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Abstractions.DTOs.Auth;
using Services.Abstractions.DTOs.Common;
using Services.Abstractions.Interfaces;
using Services.Helpers;
using System.Security.Claims;

namespace Services.Implementations;

/// <summary>
/// تنفيذ خدمة المصادقة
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
        ILogger<AuthService> logger)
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
    }

    #region Registration

    /// <inheritdoc />
    public async Task<AuthResponseDto> RegisterIndividualAsync(
        RegisterIndividualDto dto,
        CancellationToken cancellationToken = default)
    {
        // التحقق من صحة البيانات
        var validationResult = await _registerIndividualValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "بيانات التسجيل غير صالحة",
                User = null
            };
        }

        // التحقق من عدم وجود المستخدم
        if (await IsEmailExistsAsync(dto.Email, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "البريد الإلكتروني مستخدم بالفعل"
            };
        }

        if (await IsPhoneExistsAsync(dto.PhoneNumber, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "رقم الهاتف مستخدم بالفعل"
            };
        }

        // إنشاء المستخدم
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
                Message = "فشل في إنشاء الحساب: " + string.Join(", ", errors)
            };
        }

        // إضافة الدور الافتراضي
        await _userManager.AddToRoleAsync(user, "User");

        // إضافة المهارات
        if (dto.SkillIds?.Any() == true)
        {
            await AddUserSkillsAsync(user.Id, dto.SkillIds, cancellationToken);
        }

        _logger.LogInformation("Individual user registered successfully: {Email}", dto.Email);

        // إنشاء Token
        return await GenerateAuthResponseAsync(user);
    }

    /// <inheritdoc />
    public async Task<AuthResponseDto> RegisterCompanyAsync(
        RegisterCompanyDto dto,
        CancellationToken cancellationToken = default)
    {
        // التحقق من صحة البيانات
        var validationResult = await _registerCompanyValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "بيانات التسجيل غير صالحة"
            };
        }

        // التحقق من عدم وجود المستخدم
        if (await IsEmailExistsAsync(dto.Email, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "البريد الإلكتروني مستخدم بالفعل"
            };
        }

        if (await IsPhoneExistsAsync(dto.PhoneNumber, cancellationToken))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "رقم الهاتف مستخدم بالفعل"
            };
        }

        // إنشاء حساب الشركة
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
            AboutMe = dto.AboutMe,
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
                Message = "فشل في إنشاء الحساب: " + string.Join(", ", errors)
            };
        }

        // إضافة الدور الافتراضي
        await _userManager.AddToRoleAsync(user, "Company");

        // إضافة الخدمات
        if (dto.ServiceIds?.Any() == true)
        {
            await AddUserServicesAsync(user.Id, dto.ServiceIds, cancellationToken);
        }

        _logger.LogInformation("Company user registered successfully: {Email}", dto.Email);

        // إنشاء Token
        return await GenerateAuthResponseAsync(user);
    }

    #endregion

    #region Login

    /// <inheritdoc />
    public async Task<AuthResponseDto> LoginAsync(
        LoginDto dto,
        CancellationToken cancellationToken = default)
    {
        // التحقق من صحة البيانات
        var validationResult = await _loginValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "بيانات تسجيل الدخول غير صالحة"
            };
        }

        // البحث عن المستخدم بالبريد الإلكتروني أو رقم الهاتف
        var user = await FindUserByEmailOrPhoneAsync(dto.EmailOrPhone);
        if (user == null)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "البريد الإلكتروني أو كلمة المرور غير صحيحة"
            };
        }

        // التحقق من الحساب
        if (!user.IsActive)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "الحساب معطل. يرجى التواصل مع الدعم"
            };
        }

        // التحقق من كلمة المرور
        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        
        if (result.IsLockedOut)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "تم قفل الحساب مؤقتاً. حاول مرة أخرى لاحقاً"
            };
        }

        if (!result.Succeeded)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "البريد الإلكتروني أو كلمة المرور غير صحيحة"
            };
        }

        // تحديث آخر تسجيل دخول
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("User logged in successfully: {Email}", user.Email);

        // إنشاء Token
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
            return ApiResponse.Failure("المستخدم غير موجود");
        }

        // إلغاء Refresh Token
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("User logged out: {UserId}", userId);

        return ApiResponse.Success("تم تسجيل الخروج بنجاح");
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
                Message = "Token غير صالح"
            };
        }

        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Token غير صالح"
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
                Message = "Refresh Token غير صالح أو منتهي الصلاحية"
            };
        }

        // إنشاء Token جديد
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
            return ApiResponse.Failure("المستخدم غير موجود");
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);

        return ApiResponse.Success("تم إلغاء Refresh Token بنجاح");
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
            // نرجع نجاح لأسباب أمنية (عدم الكشف عن وجود الحساب)
            return ApiResponse.Success("إذا كان البريد الإلكتروني مسجلاً، ستصلك رسالة");
        }

        // إنشاء رمز التحقق (4 أرقام)
        var code = new Random().Next(1000, 9999).ToString();
        
        // حفظ الرمز في Token (يمكن استخدام Cache بديلاً)
        await _userManager.SetAuthenticationTokenAsync(
            user, 
            "PasswordReset", 
            "Code", 
            code);
        
        // حفظ وقت انتهاء الصلاحية (5 دقائق)
        await _userManager.SetAuthenticationTokenAsync(
            user, 
            "PasswordReset", 
            "ExpiresAt", 
            DateTime.UtcNow.AddMinutes(5).ToString("O"));

        // TODO: إرسال الرمز عبر البريد الإلكتروني
        _logger.LogInformation("Password reset code generated for: {Email}, Code: {Code}", dto.Email, code);

        return ApiResponse.Success("تم إرسال رمز التحقق إلى بريدك الإلكتروني");
    }

    /// <inheritdoc />
    public async Task<ApiResponse> VerifyResetCodeAsync(
        VerifyCodeDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse.Failure("رمز التحقق غير صالح");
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
            return ApiResponse.Failure("رمز التحقق غير صالح");
        }

        if (DateTime.Parse(expiresAtStr) < DateTime.UtcNow)
        {
            return ApiResponse.Failure("رمز التحقق منتهي الصلاحية");
        }

        return ApiResponse.Success("رمز التحقق صحيح");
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
            return ApiResponse.Failure("كلمة المرور وتأكيدها غير متطابقتين");
        }

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse.Failure("خطأ في إعادة تعيين كلمة المرور");
        }

        // إعادة تعيين كلمة المرور
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return ApiResponse.Failure("فشل في إعادة تعيين كلمة المرور", errors);
        }

        // حذف رموز التحقق
        await _userManager.RemoveAuthenticationTokenAsync(user, "PasswordReset", "Code");
        await _userManager.RemoveAuthenticationTokenAsync(user, "PasswordReset", "ExpiresAt");

        _logger.LogInformation("Password reset successfully for: {Email}", dto.Email);

        return ApiResponse.Success("تم تحديث كلمة المرور بنجاح");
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
            return ApiResponse.Failure("المستخدم غير موجود");
        }

        if (user.EmailConfirmed)
        {
            return ApiResponse.Success("البريد الإلكتروني مؤكد بالفعل");
        }

        // إنشاء رمز التحقق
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

        // TODO: إرسال الرمز عبر البريد الإلكتروني
        _logger.LogInformation("Email verification code generated for: {Email}, Code: {Code}", email, code);

        return ApiResponse.Success("تم إرسال رمز التحقق إلى بريدك الإلكتروني");
    }

    /// <inheritdoc />
    public async Task<ApiResponse> VerifyEmailAsync(
        VerifyCodeDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse.Failure("رمز التحقق غير صالح");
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
            return ApiResponse.Failure("رمز التحقق غير صالح");
        }

        if (DateTime.Parse(expiresAtStr) < DateTime.UtcNow)
        {
            return ApiResponse.Failure("رمز التحقق منتهي الصلاحية");
        }

        // تأكيد البريد الإلكتروني
        user.EmailConfirmed = true;
        user.IsVerified = true;
        await _userManager.UpdateAsync(user);

        // حذف رموز التحقق
        await _userManager.RemoveAuthenticationTokenAsync(user, "EmailVerification", "Code");
        await _userManager.RemoveAuthenticationTokenAsync(user, "EmailVerification", "ExpiresAt");

        _logger.LogInformation("Email verified successfully for: {Email}", dto.Email);

        return ApiResponse.Success("تم تأكيد البريد الإلكتروني بنجاح");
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
        // محاولة البحث بالبريد الإلكتروني
        var user = await _userManager.FindByEmailAsync(emailOrPhone);
        if (user != null) return user;

        // البحث برقم الهاتف
        return await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == emailOrPhone);
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(ApplicationUser user)
    {
        // إنشاء Access Token
        var (accessToken, expiresAt) = await _jwtTokenHelper.GenerateAccessTokenAsync(user);
        
        // إنشاء Refresh Token
        var (refreshToken, refreshExpiresAt) = _jwtTokenHelper.GenerateRefreshToken();
        
        // حفظ Refresh Token
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = refreshExpiresAt;
        await _userManager.UpdateAsync(user);

        // الحصول على الأدوار
        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponseDto
        {
            IsSuccess = true,
            Message = "تمت العملية بنجاح",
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
}
