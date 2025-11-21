namespace ScoutSSG08.Core.Models;

/// <summary>
/// Represents a content page with frontmatter metadata and content
/// </summary>
public record Page
{
    public string Title { get; init; } = string.Empty;
    public DateTime? Date { get; init; }
    public string Template { get; init; } = "default.html";
    public string Content { get; init; } = string.Empty;
    public string HtmlContent { get; init; } = string.Empty;
    public string RelativePath { get; init; } = string.Empty;
    public string OutputPath { get; init; } = string.Empty;
    
    // Sitemap metadata
    public bool SitemapInclude { get; init; } = true;
    public string SitemapChangeFreq { get; init; } = "monthly";
    public string SitemapPriority { get; init; } = "0.5";
    
    // Custom frontmatter fields stored as key-value pairs
    public Dictionary<string, object> CustomFields { get; init; } = new();
}
