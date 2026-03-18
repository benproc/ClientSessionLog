namespace ClientSessionLog.Web.Configuration;

public sealed class AuthOptions
{
    public const string SectionName = "Authentication";

    public string Instance { get; set; } = "https://login.microsoftonline.com/";

    public string TenantId { get; set; } = string.Empty;

    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string CallbackPath { get; set; } = "/signin-oidc";
}
