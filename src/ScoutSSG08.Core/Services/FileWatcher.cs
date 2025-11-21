namespace ScoutSSG08.Core.Services;

/// <summary>
/// Watches for file changes in the source directory
/// </summary>
public class FileWatcher : IDisposable
{
    private readonly FileSystemWatcher _watcher;
    private readonly Action _onChange;
    private readonly System.Timers.Timer _debounceTimer;
    private bool _disposed;

    public FileWatcher(string sourceDirectory, Action onChange)
    {
        _onChange = onChange;

        // Create file system watcher
        _watcher = new FileSystemWatcher(sourceDirectory)
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName,
            IncludeSubdirectories = true,
            EnableRaisingEvents = true
        };

        // Debounce timer to avoid multiple rapid rebuilds
        _debounceTimer = new System.Timers.Timer(500); // 500ms debounce
        _debounceTimer.Elapsed += (sender, e) =>
        {
            _debounceTimer.Stop();
            _onChange();
        };

        // Subscribe to events
        _watcher.Changed += OnFileChanged;
        _watcher.Created += OnFileChanged;
        _watcher.Deleted += OnFileChanged;
        _watcher.Renamed += OnFileChanged;
    }

    private void OnFileChanged(object sender, FileSystemEventArgs e)
    {
        // Ignore changes to the output directory
        if (e.FullPath.Contains("/dist/") || e.FullPath.Contains("\\dist\\"))
        {
            return;
        }

        // Restart the debounce timer
        _debounceTimer.Stop();
        _debounceTimer.Start();
    }

    public void Dispose()
    {
        if (_disposed) return;

        _watcher?.Dispose();
        _debounceTimer?.Dispose();
        _disposed = true;
    }
}
