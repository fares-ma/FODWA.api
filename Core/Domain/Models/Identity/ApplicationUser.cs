using Domain.Enums;
using Domain.Models.Common;
using Microsoft.AspNetCore.Identity;

namespace Domain.Models.Identity;

/// <summary>
/// المستخدم الأساسي - الكيان الأب لجميع أنواع المستخدمين
/// يستخدم Table-per-Hierarchy (TPH) للوراثة
/// </summary>
public class ApplicationUser : IdentityUser, IAuditableEntity
{
    #region Personal Information
    
    /// <summary>
    /// الاسم الكامل
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// صورة الملف الشخصي
    /// </summary>
    public string? ProfileImageUrl { get; set; }
    
    /// <summary>
    /// صورة الغلاف/البانر
    /// </summary>
    public string? BannerImageUrl { get; set; }
    
    /// <summary>
    /// نبذة عن المستخدم
    /// </summary>
    public string? AboutMe { get; set; }
    
    #endregion

    #region Address Information
    
    /// <summary>
    /// الدولة
    /// </summary>
    public string? Country { get; set; }
    
    /// <summary>
    /// المدينة
    /// </summary>
    public string? City { get; set; }
    
    /// <summary>
    /// الشارع
    /// </summary>
    public string? Street { get; set; }
    
    /// <summary>
    /// رقم المبنى
    /// </summary>
    public string? BuildingNumber { get; set; }
    
    /// <summary>
    /// رقم الشقة
    /// </summary>
    public string? ApartmentNumber { get; set; }
    
    #endregion

    #region Account Information
    
    /// <summary>
    /// نوع الحساب (شخصي/شركة)
    /// </summary>
    public UserType UserType { get; set; }
    
    /// <summary>
    /// هل الحساب نشط
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// هل تم التحقق من الحساب
    /// </summary>
    public bool IsVerified { get; set; } = false;
    
    /// <summary>
    /// تاريخ آخر تسجيل دخول
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
    
    /// <summary>
    /// Refresh Token لتجديد JWT
    /// </summary>
    public string? RefreshToken { get; set; }
    
    /// <summary>
    /// تاريخ انتهاء صلاحية Refresh Token
    /// </summary>
    public DateTime? RefreshTokenExpiryTime { get; set; }
    
    #endregion

    #region Terms & Conditions
    
    /// <summary>
    /// هل وافق على الشروط والأحكام
    /// </summary>
    public bool AcceptedTerms { get; set; } = false;
    
    /// <summary>
    /// تاريخ الموافقة على الشروط
    /// </summary>
    public DateTime? TermsAcceptedAt { get; set; }
    
    #endregion

    #region Audit Fields
    
    /// <summary>
    /// تاريخ الإنشاء
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// معرف المستخدم الذي أنشأ السجل
    /// </summary>
    public string? CreatedBy { get; set; }
    
    /// <summary>
    /// تاريخ آخر تحديث
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    /// <summary>
    /// معرف المستخدم الذي قام بآخر تحديث
    /// </summary>
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// هل تم الحذف (Soft Delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    /// <summary>
    /// تاريخ الحذف
    /// </summary>
    public DateTime? DeletedAt { get; set; }
    
    #endregion
}
