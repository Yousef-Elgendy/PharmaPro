namespace PharmaPro.Core.Settings;

/// <summary>
/// Strongly-typed settings for JWT, bound from IConfiguration.
/// Injected as IOptions&lt;JwtSettings&gt; so both AuthService and Program.cs
/// use the same resolved (and fallback-applied) key — no duplication.
/// </summary>
public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "PharmaPro";
    public string Audience { get; set; } = "PharmaProClients";
    public int ExpiryMinutes { get; set; } = 60;
}
