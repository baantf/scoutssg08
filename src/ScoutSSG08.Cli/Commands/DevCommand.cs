using ScoutSSG08.Core.Services;

namespace ScoutSSG08.Cli.Commands;

/// <summary>
/// Command to start development server with live reload
/// </summary>
public static class DevCommand
{
    public static async Task<int> ExecuteAsync()
    {
        var workingDirectory = Directory.GetCurrentDirectory();
        var buildService = new BuildService();

        try
        {
            // Initial build
            Console.WriteLine("🔨 Building site...");
            await buildService.BuildAsync(workingDirectory);
            Console.WriteLine();

            // Get config to determine port and directories
            var configPath = Path.Combine(workingDirectory, "config.json");
            var config = await LoadConfigAsync(configPath);
            
            var sourceDir = Path.Combine(workingDirectory, config.SourceDirectory);
            var outputDir = Path.Combine(workingDirectory, config.OutputDirectory);

            // Start dev server
            var server = new DevServer(outputDir, config.Port);
            var cts = new CancellationTokenSource();

            // Start file watcher
            using var watcher = new FileWatcher(sourceDir, () =>
            {
                Console.WriteLine($"\n📝 File changed, rebuilding... ({DateTime.Now:HH:mm:ss})");
                Task.Run(async () =>
                {
                    try
                    {
                        await buildService.BuildAsync(workingDirectory);
                        Console.WriteLine($"✅ Rebuild complete ({DateTime.Now:HH:mm:ss})");
                        
                        // Notify all connected browsers to reload
                        await server.NotifyReload();
                        Console.WriteLine($"🔄 Sent reload signal to browsers\n");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Rebuild failed: {ex.Message}\n");
                    }
                }).Wait();
            });

            // Handle Ctrl+C
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            await server.StartAsync(cts.Token);

            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Dev server failed: {ex.Message}");
            return 1;
        }
    }

    private record DevConfig(string SourceDirectory, string OutputDirectory, int Port);

    private static async Task<DevConfig> LoadConfigAsync(string configPath)
    {
        if (!File.Exists(configPath))
        {
            return new DevConfig("site", "dist", 8080);
        }

        var json = await File.ReadAllTextAsync(configPath);
        var config = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(json);

        var sourceDir = config.TryGetProperty("sourceDirectory", out var src) ? src.GetString() ?? "site" : "site";
        var outputDir = config.TryGetProperty("outputDirectory", out var dst) ? dst.GetString() ?? "dist" : "dist";
        var port = config.TryGetProperty("port", out var p) ? p.GetInt32() : 8080;

        return new DevConfig(sourceDir, outputDir, port);
    }
}

