namespace ScoutSSG08.Cli.Commands;

/// <summary>
/// Command to initialize a new SSG project
/// </summary>
public static class InitCommand
{
    public static int Execute()
    {
        var workingDirectory = Directory.GetCurrentDirectory();

        try
        {
            CreateProjectStructure(workingDirectory);
            Console.WriteLine("✅ Project initialized successfully!");
            Console.WriteLine("\nNext steps:");
            Console.WriteLine("  1. Edit config.json to configure your site");
            Console.WriteLine("  2. Add content to site/content/");
            Console.WriteLine("  3. Customize templates in site/templates/");
            Console.WriteLine("  4. Run 'scoutssg08 build' to build your site");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Initialization failed: {ex.Message}");
            return 1;
        }
    }

    private static void CreateProjectStructure(string workingDirectory)
    {
        Console.WriteLine("🚀 Initializing ScoutSSG project...");

        // Create directory structure
        var directories = new[]
        {
            "site",
            "site/content",
            "site/content/posts",
            "site/templates",
            "site/static"
        };

        foreach (var dir in directories)
        {
            var path = Path.Combine(workingDirectory, dir);
            Directory.CreateDirectory(path);
            Console.WriteLine($"✓ Created {dir}/");
        }

        // Create config.json
        CreateConfigFile(workingDirectory);

        // Create default template
        CreateDefaultTemplate(workingDirectory);

        // Create sample content
        CreateSampleContent(workingDirectory);

        // Create sample CSS
        CreateSampleCss(workingDirectory);
    }

    private static void CreateConfigFile(string workingDirectory)
    {
        var configPath = Path.Combine(workingDirectory, "config.json");
        var config = """
        {
          "sourceDirectory": "site",
          "outputDirectory": "dist",
          "port": 8080,
          "useSitemap": true,
          "baseUrl": "https://example.com",
          "siteTitle": "My Site",
          "siteDescription": "My awesome static site",
          "siteLanguage": "en"
        }
        """;

        File.WriteAllText(configPath, config);
        Console.WriteLine("✓ Created config.json");
    }

    private static void CreateDefaultTemplate(string workingDirectory)
    {
        var templatePath = Path.Combine(workingDirectory, "site/templates/default.html");
        var template = """
        <!DOCTYPE html>
        <html lang="{{ site.language }}">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>{{ title }} - {{ site.title }}</title>
            <meta name="description" content="{{ site.description }}">
            <link rel="stylesheet" href="/styles.css">
        </head>
        <body>
            <header>
                <h1>{{ site.title }}</h1>
                <nav>
                    <a href="/">Home</a>
                    <a href="/posts/">Posts</a>
                </nav>
            </header>
            
            <main>
                <article>
                    <h1>{{ title }}</h1>
                    {{ if date }}
                    <time datetime="{{ date }}">{{ date }}</time>
                    {{ end }}
                    <div class="content">
                        {{ content }}
                    </div>
                </article>
            </main>
            
            <footer>
                <p>&copy; 2024 {{ site.title }}</p>
            </footer>
        </body>
        </html>
        """;

        File.WriteAllText(templatePath, template);
        Console.WriteLine("✓ Created site/templates/default.html");
    }

    private static void CreateSampleContent(string workingDirectory)
    {
        // Create index.md
        var indexPath = Path.Combine(workingDirectory, "site/content/index.md");
        var indexContent = """
        ---
        title: "Welcome"
        date: "2024-12-07"
        template: default.html
        sitemap_priority: "1.0"
        ---
        
        # Welcome to ScoutSSG!
        
        This is your new static site generator built with C#.
        
        ## Getting Started
        
        Edit this file at `site/content/index.md` to customize your homepage.
        
        Check out the [first post](/posts/hello-world/) to see how blog posts work.
        """;

        File.WriteAllText(indexPath, indexContent);
        Console.WriteLine("✓ Created site/content/index.md");

        // Create sample post
        var postPath = Path.Combine(workingDirectory, "site/content/posts/hello-world.md");
        var postContent = """
        ---
        title: "Hello World"
        date: "2024-12-07"
        template: default.html
        sitemap_priority: "0.8"
        ---
        
        # Hello World!
        
        This is your first blog post. You can:
        
        - Write in **Markdown**
        - Add metadata in the frontmatter (the YAML section at the top)
        - Customize the template
        - Add custom fields to use in templates
        
        ## Code Example
        
        ```csharp
        public static void Main()
        {
            Console.WriteLine("Hello from ScoutSSG!");
        }
        ```
        
        Happy blogging!
        """;

        File.WriteAllText(postPath, postContent);
        Console.WriteLine("✓ Created site/content/posts/hello-world.md");
    }

    private static void CreateSampleCss(string workingDirectory)
    {
        var cssPath = Path.Combine(workingDirectory, "site/static/styles.css");
        var css = """
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, sans-serif;
            line-height: 1.6;
            color: #333;
            max-width: 800px;
            margin: 0 auto;
            padding: 2rem;
        }
        
        header {
            margin-bottom: 3rem;
            padding-bottom: 1rem;
            border-bottom: 2px solid #eee;
        }
        
        header h1 {
            margin-bottom: 1rem;
        }
        
        nav a {
            margin-right: 1rem;
            text-decoration: none;
            color: #0066cc;
        }
        
        nav a:hover {
            text-decoration: underline;
        }
        
        main {
            margin-bottom: 3rem;
        }
        
        article h1 {
            margin-bottom: 0.5rem;
        }
        
        article time {
            color: #666;
            font-size: 0.9rem;
        }
        
        .content {
            margin-top: 2rem;
        }
        
        .content h2 {
            margin-top: 2rem;
            margin-bottom: 1rem;
        }
        
        .content p {
            margin-bottom: 1rem;
        }
        
        .content ul, .content ol {
            margin-bottom: 1rem;
            margin-left: 2rem;
        }
        
        .content code {
            background: #f4f4f4;
            padding: 0.2rem 0.4rem;
            border-radius: 3px;
            font-family: 'Courier New', monospace;
        }
        
        .content pre {
            background: #f4f4f4;
            padding: 1rem;
            border-radius: 5px;
            overflow-x: auto;
            margin-bottom: 1rem;
        }
        
        .content pre code {
            background: none;
            padding: 0;
        }
        
        footer {
            padding-top: 1rem;
            border-top: 2px solid #eee;
            color: #666;
            font-size: 0.9rem;
        }
        """;

        File.WriteAllText(cssPath, css);
        Console.WriteLine("✓ Created site/static/styles.css");
    }
}
