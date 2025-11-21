namespace ScoutSSG08.Core.Models;

/// <summary>
/// Represents a parsed template file
/// </summary>
public record Template
{
    public string Name { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
}
