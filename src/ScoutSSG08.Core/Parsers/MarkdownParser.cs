using Markdig;

namespace ScoutSSG08.Core.Parsers;

/// <summary>
/// Converts Markdown content to HTML using Markdig
/// </summary>
public class MarkdownParser
{
    private readonly MarkdownPipeline _pipeline;

    public MarkdownParser()
    {
        // Configure Markdig with common extensions
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions() // Tables, task lists, etc.
            .Build();
    }

    /// <summary>
    /// Converts markdown string to HTML
    /// </summary>
    public string ToHtml(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            return string.Empty;

        return Markdown.ToHtml(markdown, _pipeline);
    }
}
