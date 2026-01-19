namespace Services.Configuration;

/// <summary>
/// External authentication settings
/// </summary>
public class ExternalAuthSettings
{
    public const string SectionName = "Authentication";
    
    public GoogleSettings Google { get; set; } = new();
    public AppleSettings Apple { get; set; } = new();
}

/// <summary>
/// Google OAuth settings
/// </summary>
public class GoogleSettings
{
    /// <summary>
    /// Web Client ID
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    
    /// <summary>
    /// Android Client ID
    /// </summary>
    public string ClientIdAndroid { get; set; } = string.Empty;
    
    /// <summary>
    /// iOS Client ID
    /// </summary>
    public string ClientIdIOS { get; set; } = string.Empty;
    
    /// <summary>
    /// Get all valid client IDs
    /// </summary>
    public IEnumerable<string> GetAllClientIds()
    {
        if (!string.IsNullOrEmpty(ClientId)) yield return ClientId;
        if (!string.IsNullOrEmpty(ClientIdAndroid)) yield return ClientIdAndroid;
        if (!string.IsNullOrEmpty(ClientIdIOS)) yield return ClientIdIOS;
    }
}

/// <summary>
/// Apple Sign In settings
/// </summary>
public class AppleSettings
{
    /// <summary>
    /// App Bundle ID / Services ID
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    
    /// <summary>
    /// Apple Team ID
    /// </summary>
    public string TeamId { get; set; } = string.Empty;
    
    /// <summary>
    /// Key ID for Sign In with Apple
    /// </summary>
    public string KeyId { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether Apple Sign In is enabled
    /// </summary>
    public bool Enabled { get; set; } = false;
}
