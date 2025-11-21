using ScoutSSG08.Cli.Commands;

namespace ScoutSSG08.Cli;

class Program
{
    static async Task<int> Main(string[] args)
    {
        if (args.Length == 0)
        {
            ShowHelp();
            return 0;
        }

        var command = args[0].ToLower();

        try
        {
            return command switch
            {
                "init" => InitCommand.Execute(),
                "build" => await BuildCommand.ExecuteAsync(),
                "dev" => await DevCommand.ExecuteAsync(),
                "serve" => await ServeCommand.ExecuteAsync(),
                "help" or "--help" or "-h" => ShowHelp(),
                _ => ShowUnknownCommand(command)
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            return 1;
        }
    }

    static int ShowHelp()
    {
        Console.WriteLine("ScoutSSG08 - A minimalist static site generator");
        Console.WriteLine();
        Console.WriteLine("Usage: scoutssg08 <command>");
        Console.WriteLine();
        Console.WriteLine("Commands:");
        Console.WriteLine("  init     Initialize a new ScoutSSG project");
        Console.WriteLine("  build    Build the static site");
        Console.WriteLine("  dev      Start development server with live reload");
        Console.WriteLine("  serve    Serve a built site");
        Console.WriteLine("  help     Show this help message");
        Console.WriteLine();
        return 0;
    }

    static int ShowUnknownCommand(string command)
    {
        Console.WriteLine($"❌ Unknown command: {command}");
        Console.WriteLine("Run 'scoutssg08 help' for usage information.");
        return 1;
    }
}
