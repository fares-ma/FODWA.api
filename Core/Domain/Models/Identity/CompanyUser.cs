using Domain.Enums;
using Domain.Models.Lookups;

namespace Domain.Models.Identity;

/// <summary>
/// Company user account
/// Contains properties specific to companies such as sector, tax number, and services
/// </summary>
public class CompanyUser : ApplicationUser
{
    public CompanyUser()
    {
        UserType = UserType.Company;
    }

    #region Company Information
    
    /// <summary>
    /// Business sector ID
    /// </summary>
    public Guid? BusinessSectorId { get; set; }
    
    /// <summary>
    /// Business sector
    /// </summary>
    public virtual Sector? BusinessSector { get; set; }
    
    /// <summary>
    /// Tax number
    /// </summary>
    public string? TaxNumber { get; set; }
    
    /// <summary>
    /// Commercial registration number
    /// </summary>
    public string? CommercialRegistrationNumber { get; set; }
    
    /// <summary>
    /// Company website URL
    /// </summary>
    public string? WebsiteUrl { get; set; }
    
    #endregion

    #region Navigation Properties
    
    /// <summary>
    /// Services provided by the company
    /// </summary>
    public virtual ICollection<UserService> UserServices { get; set; } = new List<UserService>();
    
    #endregion
}
