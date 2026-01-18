namespace Services.Configuration;

/// <summary>
/// إعدادات JWT
/// </summary>
public class JwtSettings
{
    public const string SectionName = "JwtSettings";
    
    /// <summary>
    /// المفتاح السري
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;
    
    /// <summary>
    /// مُصدر Token
    /// </summary>
    public string Issuer { get; set; } = string.Empty;
    
    /// <summary>
    /// الجمهور المستهدف
    /// </summary>
    public string Audience { get; set; } = string.Empty;
    
    /// <summary>
    /// مدة صلاحية Access Token بالدقائق
    /// </summary>
    public int AccessTokenExpirationMinutes { get; set; } = 60;
    
    /// <summary>
    /// مدة صلاحية Refresh Token بالأيام
    /// </summary>
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
