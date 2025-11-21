using ScoutSSG08.Core.Models;

namespace ScoutSSG08.Core.Parsers;

/// <summary>
/// Combines frontmatter and markdown parsing to create Page objects
/// </summary>
public class ContentParser
{
    private readonly FrontmatterParser _frontmatterParser;
    private readonly MarkdownParser _markdownParser;

    public ContentParser()
    {
        _frontmatterParser = new FrontmatterParser();
        _markdownParser = new MarkdownParser();
    }

    /// <summary>
    /// Parses a markdown file into a Page object
    /// </summary>
    public Page ParsePage(string fileContent, string relativePath)
    {
        var (frontmatter, content) = _frontmatterParser.Parse(fileContent);
        var htmlContent = _markdownParser.ToHtml(content);

        // Extract standard fields from frontmatter
        var title = _frontmatterParser.GetValue(frontmatter, "title", string.Empty);
        var template = _frontmatterParser.GetValue(frontmatter, "template", "default.html");
        var dateStr = _frontmatterParser.GetValue(frontmatter, "date", string.Empty);
        
        // Parse date if provided
        DateTime? date = null;
        if (!string.IsNullOrEmpty(dateStr) && DateTime.TryParse(dateStr, out var parsedDate))
        {
            date = parsedDate;
        }

        // Sitemap fields
        var sitemapInclude = _frontmatterParser.GetValue(frontmatter, "sitemap_include", true);
        var sitemapChangeFreq = _frontmatterParser.GetValue(frontmatter, "sitemap_change_freq", "monthly");
        var sitemapPriority = _frontmatterParser.GetValue(frontmatter, "sitemap_priority", "0.5");

        // Calculate output path (e.g., "posts/my-post.md" -> "posts/my-post/index.html")
        var outputPath = CalculateOutputPath(relativePath);

        // Store all frontmatter fields (including custom ones) for template access
        var customFields = new Dictionary<string, object>(frontmatter);

        return new Page
        {
            Title = title,
            Date = date,
            Template = template,
            Content = content,
            HtmlContent = htmlContent,
            RelativePath = relativePath,
            OutputPath = outputPath,
            SitemapInclude = sitemapInclude,
            SitemapChangeFreq = sitemapChangeFreq,
            SitemapPriority = sitemapPriority,
            CustomFields = customFields
        };
    }

    private string CalculateOutputPath(string relativePath)
    {
        // Convert "content/posts/my-post.md" to "posts/my-post/index.html"
        // Special case: "content/index.md" becomes "index.html"
        
        var pathWithoutExtension = Path.ChangeExtension(relativePath, null);
        
        if (pathWithoutExtension.EndsWith("index", StringComparison.OrdinalIgnoreCase))
        {
            return "index.html";
        }

        return Path.Combine(pathWithoutExtension, "index.html");
    }
}
