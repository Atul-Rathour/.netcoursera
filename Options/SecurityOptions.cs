namespace UserManagementAPI.Options;

public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    /// <summary>When false, all requests are allowed (use only for local troubleshooting).</summary>
    public bool RequireAuthentication { get; set; } = true;

    /// <summary>Plain-text bearer tokens accepted for this deployment (replace in production).</summary>
    public List<string> ValidBearerTokens { get; set; } = new();
}
