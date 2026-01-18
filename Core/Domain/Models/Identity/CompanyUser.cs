using Domain.Enums;
using Domain.Models.Lookups;

namespace Domain.Models.Identity;

/// <summary>
/// حساب الشركة
/// يحتوي على خصائص خاصة بالشركات مثل القطاع والرقم الضريبي والخدمات
/// </summary>
public class CompanyUser : ApplicationUser
{
    public CompanyUser()
    {
        UserType = UserType.Company;
    }

    #region Company Information
    
    /// <summary>
    /// معرف قطاع العمل
    /// </summary>
    public Guid? BusinessSectorId { get; set; }
    
    /// <summary>
    /// قطاع العمل
    /// </summary>
    public virtual Sector? BusinessSector { get; set; }
    
    /// <summary>
    /// الرقم الضريبي
    /// </summary>
    public string? TaxNumber { get; set; }
    
    /// <summary>
    /// رقم السجل التجاري
    /// </summary>
    public string? CommercialRegistrationNumber { get; set; }
    
    /// <summary>
    /// موقع الشركة الإلكتروني
    /// </summary>
    public string? WebsiteUrl { get; set; }
    
    #endregion

    #region Navigation Properties
    
    /// <summary>
    /// الخدمات التي تقدمها الشركة
    /// </summary>
    public virtual ICollection<UserService> UserServices { get; set; } = new List<UserService>();
    
    #endregion
}
