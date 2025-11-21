namespace ScoutSSG08.Core.Models;

/// <summary>
/// Represents the site configuration loaded from config.json
/// </summary>
public record SiteConfig
{
    public string SourceDirectory { get; init; } = "site";
    public string OutputDirectory { get; init; } = "dist";
    public int Port { get; init; } = 8080;
    public bool UseSitemap { get; init; } = true;
    public string BaseUrl { get; init; } = string.Empty;
    public string SiteTitle { get; init; } = string.Empty;
    public string SiteDescription { get; init; } = string.Empty;
    public string SiteLanguage { get; init; } = "en";
}
