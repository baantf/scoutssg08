using ScoutSSG08.Core.Services;

namespace ScoutSSG08.Cli.Commands;

/// <summary>
/// Command to serve a built site
/// </summary>
public static class ServeCommand
{
    public static async Task<int> ExecuteAsync()
    {
        var workingDirectory = Directory.GetCurrentDirectory();

        try
        {
            // Get config to determine port and output directory
            var configPath = Path.Combine(workingDirectory, "config.json");
            var config = await LoadConfigAsync(configPath);
            
            var outputDir = Path.Combine(workingDirectory, config.OutputDirectory);

            // Check if output directory exists
            if (!Directory.Exists(outputDir))
            {
                Console.WriteLine($"❌ Output directory not found: {outputDir}");
                Console.WriteLine("Run 'scoutssg08 build' first to generate the site.");
                return 1;
            }

            // Start server
            var server = new DevServer(outputDir, config.Port);
            var cts = new CancellationTokenSource();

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
            Console.WriteLine($"❌ Server failed: {ex.Message}");
            return 1;
        }
    }

    private record ServeConfig(string OutputDirectory, int Port);

    private static async Task<ServeConfig> LoadConfigAsync(string configPath)
    {
        if (!File.Exists(configPath))
        {
            return new ServeConfig("dist", 8080);
        }

        var json = await File.ReadAllTextAsync(configPath);
        var config = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(json);

        var outputDir = config.TryGetProperty("outputDirectory", out var dst) ? dst.GetString() ?? "dist" : "dist";
        var port = config.TryGetProperty("port", out var p) ? p.GetInt32() : 8080;

        return new ServeConfig(outputDir, port);
    }
}
