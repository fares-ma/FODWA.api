namespace Services.Abstractions.DTOs.Auth;

/// <summary>
/// DTO لتسجيل حساب شركة
/// </summary>
public record RegisterCompanyDto
{
    #region Required Fields
    
    /// <summary>
    /// اسم الشركة
    /// </summary>
    public required string FullName { get; init; }
    
    /// <summary>
    /// البريد الإلكتروني
    /// </summary>
    public required string Email { get; init; }
    
    /// <summary>
    /// رقم الهاتف
    /// </summary>
    public required string PhoneNumber { get; init; }
    
    /// <summary>
    /// كلمة المرور
    /// </summary>
    public required string Password { get; init; }
    
    /// <summary>
    /// تأكيد كلمة المرور
    /// </summary>
    public required string ConfirmPassword { get; init; }
    
    /// <summary>
    /// الدولة
    /// </summary>
    public required string Country { get; init; }
    
    /// <summary>
    /// الموافقة على الشروط والأحكام
    /// </summary>
    public required bool AcceptTerms { get; init; }
    
    #endregion

    #region Optional Fields
    
    /// <summary>
    /// المدينة
    /// </summary>
    public string? City { get; init; }
    
    /// <summary>
    /// الشارع
    /// </summary>
    public string? Street { get; init; }
    
    /// <summary>
    /// رقم المبنى
    /// </summary>
    public string? BuildingNumber { get; init; }
    
    /// <summary>
    /// رقم الشقة
    /// </summary>
    public string? ApartmentNumber { get; init; }
    
    /// <summary>
    /// معرف قطاع العمل
    /// </summary>
    public Guid? BusinessSectorId { get; init; }
    
    /// <summary>
    /// الرقم الضريبي
    /// </summary>
    public string? TaxNumber { get; init; }
    
    /// <summary>
    /// نبذة عن الشركة
    /// </summary>
    public string? AboutMe { get; init; }
    
    /// <summary>
    /// قائمة معرفات الخدمات
    /// </summary>
    public List<Guid>? ServiceIds { get; init; }
    
    #endregion
}
