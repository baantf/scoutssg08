using ScoutSSG08.Core.Services;

namespace ScoutSSG08.Cli.Commands;

/// <summary>
/// Command to build the static site
/// </summary>
public static class BuildCommand
{
    public static async Task<int> ExecuteAsync()
    {
        var workingDirectory = Directory.GetCurrentDirectory();
        var buildService = new BuildService();

        try
        {
            await buildService.BuildAsync(workingDirectory);
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Build failed: {ex.Message}");
            return 1;
        }
    }
}
