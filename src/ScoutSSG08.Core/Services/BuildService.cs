using System.Text.Json;
using ScoutSSG08.Core.Models;
using ScoutSSG08.Core.Parsers;
using ScoutSSG08.Core.Generators;

namespace ScoutSSG08.Core.Services;

/// <summary>
/// Main service that orchestrates the entire build process
/// </summary>
public class BuildService
{
    private readonly ContentParser _contentParser;
    private readonly HtmlGenerator _htmlGenerator;
    private readonly SitemapGenerator _sitemapGenerator;

    public BuildService()
    {
        _contentParser = new ContentParser();
        _htmlGenerator = new HtmlGenerator();
        _sitemapGenerator = new SitemapGenerator();
    }

    /// <summary>
    /// Builds the entire site
    /// </summary>
    /// <param name="workingDirectory">The directory containing config.json</param>
    public async Task BuildAsync(string workingDirectory)
    {
        Console.WriteLine("🚀 Starting build...");

        // 1. Load configuration
        var config = await LoadConfigAsync(workingDirectory);
        Console.WriteLine($"✓ Loaded config from {workingDirectory}");

        var sourceDir = Path.Combine(workingDirectory, config.SourceDirectory);
        var outputDir = Path.Combine(workingDirectory, config.OutputDirectory);

        // 2. Clean output directory
        if (Directory.Exists(outputDir))
        {
            Directory.Delete(outputDir, recursive: true);
        }
        Directory.CreateDirectory(outputDir);
        Console.WriteLine($"✓ Cleaned output directory: {outputDir}");

        // 3. Load templates
        var templates = await LoadTemplatesAsync(sourceDir);
        Console.WriteLine($"✓ Loaded {templates.Count} template(s)");

        // 4. Parse all content files
        var pages = await ParseContentAsync(sourceDir);
        Console.WriteLine($"✓ Parsed {pages.Count} page(s)");

        // 5. Generate HTML for each page
        await GenerateHtmlAsync(pages, templates, config, outputDir);
        Console.WriteLine($"✓ Generated HTML pages");

        // 6. Generate sitemap if enabled
        if (config.UseSitemap)
        {
            await GenerateSitemapAsync(pages, config, outputDir);
            Console.WriteLine($"✓ Generated sitemap.xml");
        }

        // 7. Copy static files
        CopyStaticFiles(sourceDir, outputDir);
        Console.WriteLine($"✓ Copied static files");

        Console.WriteLine($"✅ Build complete! Output: {outputDir}");
    }

    private async Task<SiteConfig> LoadConfigAsync(string workingDirectory)
    {
        var configPath = Path.Combine(workingDirectory, "config.json");
        
        if (!File.Exists(configPath))
        {
            // Return default config if file doesn't exist
            return new SiteConfig();
        }

        var json = await File.ReadAllTextAsync(configPath);
        var config = JsonSerializer.Deserialize<SiteConfig>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return config ?? new SiteConfig();
    }

    private async Task<Dictionary<string, Models.Template>> LoadTemplatesAsync(string sourceDir)
    {
        var templatesDir = Path.Combine(sourceDir, "templates");
        var templates = new Dictionary<string, Models.Template>();

        if (!Directory.Exists(templatesDir))
        {
            return templates;
        }

        var templateFiles = Directory.GetFiles(templatesDir, "*.html", SearchOption.AllDirectories);

        foreach (var filePath in templateFiles)
        {
            var fileName = Path.GetFileName(filePath);
            var content = await File.ReadAllTextAsync(filePath);

            templates[fileName] = new Models.Template
            {
                Name = fileName,
                Content = content,
                FilePath = filePath
            };
        }

        return templates;
    }

    private async Task<List<Page>> ParseContentAsync(string sourceDir)
    {
        var contentDir = Path.Combine(sourceDir, "content");
        var pages = new List<Page>();

        if (!Directory.Exists(contentDir))
        {
            return pages;
        }

        var markdownFiles = Directory.GetFiles(contentDir, "*.md", SearchOption.AllDirectories);

        foreach (var filePath in markdownFiles)
        {
            var fileContent = await File.ReadAllTextAsync(filePath);
            var relativePath = Path.GetRelativePath(contentDir, filePath);
            
            var page = _contentParser.ParsePage(fileContent, relativePath);
            pages.Add(page);
        }

        return pages;
    }

    private async Task GenerateHtmlAsync(List<Page> pages, Dictionary<string, Models.Template> templates, SiteConfig config, string outputDir)
    {
        foreach (var page in pages)
        {
            // Get the template for this page
            if (!templates.TryGetValue(page.Template, out var template))
            {
                Console.WriteLine($"⚠️  Warning: Template '{page.Template}' not found for page '{page.RelativePath}', skipping...");
                continue;
            }

            // Render the page
            var html = _htmlGenerator.Render(page, template, config);

            // Write to output directory
            var outputPath = Path.Combine(outputDir, page.OutputPath);
            var outputFileDir = Path.GetDirectoryName(outputPath);
            
            if (!string.IsNullOrEmpty(outputFileDir))
            {
                Directory.CreateDirectory(outputFileDir);
            }

            await File.WriteAllTextAsync(outputPath, html);
        }
    }

    private async Task GenerateSitemapAsync(List<Page> pages, SiteConfig config, string outputDir)
    {
        var sitemapXml = _sitemapGenerator.Generate(pages, config);
        var sitemapPath = Path.Combine(outputDir, "sitemap.xml");
        await File.WriteAllTextAsync(sitemapPath, sitemapXml);
    }

    private void CopyStaticFiles(string sourceDir, string outputDir)
    {
        var staticDir = Path.Combine(sourceDir, "static");

        if (!Directory.Exists(staticDir))
        {
            return;
        }

        var staticFiles = Directory.GetFiles(staticDir, "*", SearchOption.AllDirectories);

        foreach (var filePath in staticFiles)
        {
            var relativePath = Path.GetRelativePath(staticDir, filePath);
            var outputPath = Path.Combine(outputDir, relativePath);
            var outputFileDir = Path.GetDirectoryName(outputPath);

            if (!string.IsNullOrEmpty(outputFileDir))
            {
                Directory.CreateDirectory(outputFileDir);
            }

            File.Copy(filePath, outputPath, overwrite: true);
        }
    }
}
