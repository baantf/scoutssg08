using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ScoutSSG08.Core.Parsers;

/// <summary>
/// Parses YAML frontmatter from markdown files
/// </summary>
public class FrontmatterParser
{
    private readonly IDeserializer _deserializer;

    public FrontmatterParser()
    {
        _deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .IgnoreUnmatchedProperties() // Don't fail on unknown fields
            .Build();
    }

    /// <summary>
    /// Extracts frontmatter and content from a markdown file
    /// Returns (frontmatter dictionary, remaining content)
    /// </summary>
    public (Dictionary<string, object> Frontmatter, string Content) Parse(string fileContent)
    {
        if (string.IsNullOrWhiteSpace(fileContent))
            return (new Dictionary<string, object>(), string.Empty);

        // Check if file starts with frontmatter delimiter
        if (!fileContent.TrimStart().StartsWith("---"))
            return (new Dictionary<string, object>(), fileContent);

        var lines = fileContent.Split('\n');
        var frontmatterLines = new List<string>();
        var contentLines = new List<string>();
        var inFrontmatter = false;
        var frontmatterClosed = false;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];

            // First --- starts frontmatter
            if (i == 0 && line.Trim() == "---")
            {
                inFrontmatter = true;
                continue;
            }

            // Second --- closes frontmatter
            if (inFrontmatter && line.Trim() == "---")
            {
                inFrontmatter = false;
                frontmatterClosed = true;
                continue;
            }

            if (inFrontmatter)
            {
                frontmatterLines.Add(line);
            }
            else if (frontmatterClosed)
            {
                contentLines.Add(line);
            }
        }

        var frontmatterYaml = string.Join('\n', frontmatterLines);
        var content = string.Join('\n', contentLines).Trim();

        Dictionary<string, object> frontmatter;
        try
        {
            frontmatter = _deserializer.Deserialize<Dictionary<string, object>>(frontmatterYaml)
                ?? new Dictionary<string, object>();
        }
        catch
        {
            // If YAML parsing fails, return empty frontmatter
            frontmatter = new Dictionary<string, object>();
        }

        return (frontmatter, content);
    }

    /// <summary>
    /// Gets a typed value from frontmatter dictionary, or returns default
    /// </summary>
    public T GetValue<T>(Dictionary<string, object> frontmatter, string key, T defaultValue)
    {
        if (!frontmatter.TryGetValue(key, out var value))
            return defaultValue;

        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return defaultValue;
        }
    }
}
