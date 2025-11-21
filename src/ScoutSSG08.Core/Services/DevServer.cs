using System.Net;
using System.Net.WebSockets;
using System.Text;

namespace ScoutSSG08.Core.Services;

/// <summary>
/// Simple HTTP server for development with WebSocket live reload support
/// </summary>
public class DevServer
{
    private readonly string _outputDirectory;
    private readonly int _port;
    private HttpListener? _listener;
    private readonly List<WebSocket> _webSocketClients = new();
    private readonly object _clientsLock = new();

    public DevServer(string outputDirectory, int port)
    {
        _outputDirectory = outputDirectory;
        _port = port;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://localhost:{_port}/");

        try
        {
            _listener.Start();
            Console.WriteLine($"🌐 Server running at http://localhost:{_port}/");
            Console.WriteLine($"🔌 WebSocket live reload enabled");
            Console.WriteLine("Press Ctrl+C to stop...");

            // Register callback to stop listener when cancellation is requested
            using var registration = cancellationToken.Register(() =>
            {
                _listener?.Stop();
            });

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context, cancellationToken), cancellationToken);
                }
                catch (HttpListenerException) when (cancellationToken.IsCancellationRequested)
                {
                    // Expected when listener is stopped due to cancellation
                    break;
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Console.WriteLine($"Server error: {ex.Message}");
        }
        finally
        {
            await CloseAllWebSockets();
            _listener?.Stop();
        }
    }

    /// <summary>
    /// Notify all connected clients to reload
    /// </summary>
    public async Task NotifyReload()
    {
        var message = Encoding.UTF8.GetBytes("reload");
        var tasks = new List<Task>();

        lock (_clientsLock)
        {
            foreach (var client in _webSocketClients.ToList())
            {
                if (client.State == WebSocketState.Open)
                {
                    tasks.Add(client.SendAsync(
                        new ArraySegment<byte>(message),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None
                    ));
                }
            }
        }

        await Task.WhenAll(tasks);
    }

    private async void HandleRequest(HttpListenerContext context, CancellationToken cancellationToken)
    {
        try
        {
            var request = context.Request;
            var response = context.Response;

            // Check if this is a WebSocket request
            if (request.IsWebSocketRequest)
            {
                await HandleWebSocketRequest(context, cancellationToken);
                return;
            }

            // Get the requested path
            var path = request.Url?.AbsolutePath ?? "/";
            if (path == "/")
            {
                path = "/index.html";
            }

            // Clean the path and combine with output directory
            path = path.TrimStart('/');
            var filePath = Path.Combine(_outputDirectory, path);

            // Check if file exists
            if (File.Exists(filePath))
            {
                // Determine content type
                var contentType = GetContentType(filePath);
                response.ContentType = contentType;

                // Read file
                var fileBytes = File.ReadAllBytes(filePath);

                // Inject live reload script for HTML files
                if (contentType == "text/html")
                {
                    fileBytes = InjectLiveReloadScript(fileBytes);
                }

                response.ContentLength64 = fileBytes.Length;
                response.OutputStream.Write(fileBytes, 0, fileBytes.Length);
            }
            else
            {
                // 404 Not Found
                response.StatusCode = 404;
                var message = Encoding.UTF8.GetBytes("404 - File Not Found");
                response.ContentLength64 = message.Length;
                response.OutputStream.Write(message, 0, message.Length);
            }

            response.OutputStream.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Request error: {ex.Message}");
        }
    }

    private async Task HandleWebSocketRequest(HttpListenerContext context, CancellationToken cancellationToken)
    {
        WebSocket? webSocket = null;
        try
        {
            var wsContext = await context.AcceptWebSocketAsync(null);
            webSocket = wsContext.WebSocket;

            lock (_clientsLock)
            {
                _webSocketClients.Add(webSocket);
            }

            Console.WriteLine($"🔌 WebSocket client connected (Total: {_webSocketClients.Count})");

            // Keep connection alive and listen for messages
            var buffer = new byte[1024];
            while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
                
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WebSocket error: {ex.Message}");
        }
        finally
        {
            if (webSocket != null)
            {
                lock (_clientsLock)
                {
                    _webSocketClients.Remove(webSocket);
                }
                Console.WriteLine($"🔌 WebSocket client disconnected (Total: {_webSocketClients.Count})");
                webSocket.Dispose();
            }
        }
    }

    private byte[] InjectLiveReloadScript(byte[] htmlBytes)
    {
        var html = Encoding.UTF8.GetString(htmlBytes);
        
        // Only inject if not already present
        if (html.Contains("__SCOUTSSG_LIVE_RELOAD__"))
        {
            return htmlBytes;
        }

        var script = $@"
<script id=""__SCOUTSSG_LIVE_RELOAD__"">
(function() {{
    const ws = new WebSocket('ws://localhost:{_port}');
    
    ws.onopen = () => {{
        console.log('🔌 Live reload connected');
    }};
    
    ws.onmessage = (event) => {{
        if (event.data === 'reload') {{
            console.log('🔄 Reloading page...');
            location.reload();
        }}
    }};
    
    ws.onclose = () => {{
        console.log('❌ Live reload disconnected');
        // Try to reconnect after 1 second
        setTimeout(() => {{
            location.reload();
        }}, 1000);
    }};
    
    ws.onerror = (error) => {{
        console.error('WebSocket error:', error);
    }};
}})();
</script>
</body>";

        // Inject before closing body tag
        html = html.Replace("</body>", script);
        
        return Encoding.UTF8.GetBytes(html);
    }

    private async Task CloseAllWebSockets()
    {
        var tasks = new List<Task>();
        
        lock (_clientsLock)
        {
            foreach (var client in _webSocketClients.ToList())
            {
                if (client.State == WebSocketState.Open)
                {
                    tasks.Add(client.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Server shutting down",
                        CancellationToken.None
                    ));
                }
            }
            _webSocketClients.Clear();
        }

        await Task.WhenAll(tasks);
    }

    private static string GetContentType(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return extension switch
        {
            ".html" => "text/html",
            ".css" => "text/css",
            ".js" => "application/javascript",
            ".json" => "application/json",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".svg" => "image/svg+xml",
            ".ico" => "image/x-icon",
            ".xml" => "application/xml",
            ".txt" => "text/plain",
            _ => "application/octet-stream"
        };
    }

    public void Stop()
    {
        _listener?.Stop();
    }
}
