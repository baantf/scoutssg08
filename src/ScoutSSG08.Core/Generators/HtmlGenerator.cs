using Scriban;
using ScoutSSG08.Core.Models;

namespace ScoutSSG08.Core.Generators;

/// <summary>
/// Generates HTML by rendering templates with page data
/// </summary>
public class HtmlGenerator
{
    /// <summary>
    /// Renders a page using its template
    /// </summary>
    /// <param name="page">The page to render</param>
    /// <param name="template">The template to use</param>
    /// <param name="siteConfig">Site-wide configuration</param>
    /// <returns>Rendered HTML string</returns>
    public string Render(Page page, Models.Template template, SiteConfig siteConfig)
    {
        var scribanTemplate = Scriban.Template.Parse(template.Content);

        // Create a model object with all data available to the template
        var model = new
        {
            // Page data
            title = page.Title,
            date = page.Date,
            content = page.HtmlContent,
            
            // Site config
            site = new
            {
                title = siteConfig.SiteTitle,
                description = siteConfig.SiteDescription,
                base_url = siteConfig.BaseUrl,
                language = siteConfig.SiteLanguage
            },
            
            // Custom frontmatter fields
            custom = page.CustomFields
        };

        return scribanTemplate.Render(model);
    }

    /// <summary>
    /// Renders a template with custom data (for index pages, lists, etc.)
    /// </summary>
    public string RenderCustom(Models.Template template, object model)
    {
        var scribanTemplate = Scriban.Template.Parse(template.Content);
        return scribanTemplate.Render(model);
    }
}
