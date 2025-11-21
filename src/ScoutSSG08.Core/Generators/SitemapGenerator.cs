using System.Text;
using System.Xml;
using ScoutSSG08.Core.Models;

namespace ScoutSSG08.Core.Generators;

/// <summary>
/// Generates sitemap.xml for SEO
/// </summary>
public class SitemapGenerator
{
    /// <summary>
    /// Generates a sitemap.xml from pages
    /// </summary>
    public string Generate(IEnumerable<Page> pages, SiteConfig config)
    {
        var sb = new StringBuilder();
        var settings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = Encoding.UTF8
        };

        using (var writer = XmlWriter.Create(sb, settings))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");

            foreach (var page in pages.Where(p => p.SitemapInclude))
            {
                writer.WriteStartElement("url");
                
                // <loc>
                var url = CombineUrl(config.BaseUrl, page.OutputPath);
                writer.WriteElementString("loc", url);
                
                // <lastmod>
                if (page.Date.HasValue)
                {
                    writer.WriteElementString("lastmod", page.Date.Value.ToString("yyyy-MM-dd"));
                }
                
                // <changefreq>
                writer.WriteElementString("changefreq", page.SitemapChangeFreq);
                
                // <priority>
                writer.WriteElementString("priority", page.SitemapPriority);
                
                writer.WriteEndElement(); // url
            }

            writer.WriteEndElement(); // urlset
            writer.WriteEndDocument();
        }

        return sb.ToString();
    }

    private string CombineUrl(string baseUrl, string path)
    {
        // Remove trailing slash from base URL
        baseUrl = baseUrl.TrimEnd('/');
        
        // Remove leading slash from path
        path = path.TrimStart('/');
        
        return $"{baseUrl}/{path}";
    }
}
