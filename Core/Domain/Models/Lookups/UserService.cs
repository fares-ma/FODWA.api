using Domain.Models.Identity;

namespace Domain.Models.Lookups;

/// <summary>
/// Junction table between companies and services (Many-to-Many)
/// </summary>
public class UserService
{
    /// <summary>
    /// Company user ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// Company navigation property
    /// </summary>
    public virtual CompanyUser User { get; set; } = null!;
    
    /// <summary>
    /// Service ID
    /// </summary>
    public Guid ServiceId { get; set; }
    
    /// <summary>
    /// Service navigation property
    /// </summary>
    public virtual Service Service { get; set; } = null!;
    
    /// <summary>
    /// Custom description for the provided service
    /// </summary>
    public string? CustomDescription { get; set; }
    
    /// <summary>
    /// Whether the service is currently available
    /// </summary>
    public bool IsAvailable { get; set; } = true;
    
    /// <summary>
    /// Date added
    /// </summary>
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
