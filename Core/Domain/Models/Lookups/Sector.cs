using Domain.Models.Common;
using Domain.Models.Identity;

namespace Domain.Models.Lookups;

/// <summary>
/// Business sectors lookup table
/// </summary>
public class Sector : BaseEntity
{
    /// <summary>
    /// Sector name in Arabic
    /// </summary>
    public string NameAr { get; set; } = string.Empty;
    
    /// <summary>
    /// Sector name in English
    /// </summary>
    public string NameEn { get; set; } = string.Empty;
    
    /// <summary>
    /// Sector description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Sector icon URL
    /// </summary>
    public string? IconUrl { get; set; }
    
    /// <summary>
    /// Whether the sector is active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    #region Navigation Properties
    
    /// <summary>
    /// Companies belonging to this sector
    /// </summary>
    public virtual ICollection<CompanyUser> Companies { get; set; } = new List<CompanyUser>();
    
    #endregion
}
