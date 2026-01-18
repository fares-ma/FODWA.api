using Domain.Models.Identity;

namespace Domain.Models.Lookups;

/// <summary>
/// جدول الربط بين المستخدمين والمهارات (Many-to-Many)
/// </summary>
public class UserSkill
{
    /// <summary>
    /// معرف المستخدم
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// المستخدم
    /// </summary>
    public virtual IndividualUser User { get; set; } = null!;
    
    /// <summary>
    /// معرف المهارة
    /// </summary>
    public Guid SkillId { get; set; }
    
    /// <summary>
    /// المهارة
    /// </summary>
    public virtual Skill Skill { get; set; } = null!;
    
    /// <summary>
    /// مستوى الخبرة (1-5)
    /// </summary>
    public int? ProficiencyLevel { get; set; }
    
    /// <summary>
    /// سنوات الخبرة
    /// </summary>
    public int? YearsOfExperience { get; set; }
    
    /// <summary>
    /// تاريخ الإضافة
    /// </summary>
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
