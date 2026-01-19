using Domain.Models.Common;

namespace Domain.Models.Lookups;

/// <summary>
/// Services lookup table
/// </summary>
public class Service : BaseEntity
{
    /// <summary>
    /// Service name in Arabic
    /// </summary>
    public string NameAr { get; set; } = string.Empty;
    
    /// <summary>
    /// Service name in English
    /// </summary>
    public string NameEn { get; set; } = string.Empty;
    
    /// <summary>
    /// Service description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Service icon URL
    /// </summary>
    public string? IconUrl { get; set; }
    
    /// <summary>
    /// Whether the service is active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    #region Navigation Properties
    
    /// <summary>
    /// Companies providing this service
    /// </summary>
    public virtual ICollection<UserService> UserServices { get; set; } = new List<UserService>();
    
    #endregion
}
