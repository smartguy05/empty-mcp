using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using Newtonsoft.Json;
using Mcp.Models;

namespace Mcp.Services;

public class WebSocketConnectionManager
{
    private readonly ConcurrentDictionary<string, WebSocketConnection> _connections = new();
    private readonly ConcurrentDictionary<string, HashSet<string>> _resourceSubscriptions = new();
    private readonly ILogger<WebSocketConnectionManager> _logger;

    public WebSocketConnectionManager(ILogger<WebSocketConnectionManager> logger)
    {
        _logger = logger;
    }

    public async Task HandleWebSocketAsync(WebSocket webSocket, string connectionId)
    {
        var connection = new WebSocketConnection(connectionId, webSocket);
        _connections.TryAdd(connectionId, connection);

        _logger.LogInformation("WebSocket connection established: {ConnectionId}", connectionId);

        try
        {
            await ReceiveLoop(connection);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in WebSocket connection {ConnectionId}", connectionId);
        }
        finally
        {
            await RemoveConnectionAsync(connectionId);
        }
    }

    private async Task ReceiveLoop(WebSocketConnection connection)
    {
        var buffer = new byte[4096];
        var messageBuilder = new StringBuilder();

        while (connection.WebSocket.State == WebSocketState.Open)
        {
            var result = await connection.WebSocket.ReceiveAsync(
                new ArraySegment<byte>(buffer), CancellationToken.None);

            if (result.MessageType == WebSocketMessageType.Text)
            {
                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                messageBuilder.Append(message);

                if (result.EndOfMessage)
                {
                    var fullMessage = messageBuilder.ToString();
                    messageBuilder.Clear();
                    await ProcessMessageAsync(connection, fullMessage);
                }
            }
            else if (result.MessageType == WebSocketMessageType.Close)
            {
                await connection.WebSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                break;
            }
        }
    }

    private async Task ProcessMessageAsync(WebSocketConnection connection, string message)
    {
        try
        {
            var request = JsonConvert.DeserializeObject<RpcRequest>(message);
            if (request?.Method == "resources/subscribe" && request.Params != null)
            {
                var uri = request.Params["uri"]?.ToString();
                if (!string.IsNullOrEmpty(uri))
                {
                    await SubscribeToResourceAsync(connection.Id, uri);
                    
                    var response = new RpcResponse
                    {
                        Id = request.Id,
                        Jsonrpc = "2.0",
                        Result = new { subscribed = true }
                    };
                    
                    await SendMessageAsync(connection, JsonConvert.SerializeObject(response));
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing WebSocket message from {ConnectionId}", connection.Id);
        }
    }

    private async Task SubscribeToResourceAsync(string connectionId, string uri)
    {
        if (!_resourceSubscriptions.ContainsKey(uri))
        {
            _resourceSubscriptions[uri] = new HashSet<string>();
        }
        
        _resourceSubscriptions[uri].Add(connectionId);
        _logger.LogInformation("Connection {ConnectionId} subscribed to resource {Uri}", connectionId, uri);
        
        await Task.CompletedTask;
    }

    public async Task NotifyResourceChangedAsync(string uri)
    {
        if (_resourceSubscriptions.TryGetValue(uri, out var subscribers))
        {
            var notification = new
            {
                jsonrpc = "2.0",
                method = "notifications/resources/updated",
                @params = new { uri }
            };

            var message = JsonConvert.SerializeObject(notification);
            var tasks = new List<Task>();

            foreach (var connectionId in subscribers.ToList())
            {
                if (_connections.TryGetValue(connectionId, out var connection))
                {
                    tasks.Add(SendMessageAsync(connection, message));
                }
                else
                {
                    subscribers.Remove(connectionId);
                }
            }

            await Task.WhenAll(tasks);
            _logger.LogInformation("Notified {Count} subscribers about resource change: {Uri}", tasks.Count, uri);
        }
    }

    public async Task NotifyListChangedAsync(string listType)
    {
        var notification = new
        {
            jsonrpc = "2.0",
            method = $"notifications/{listType}/list_changed"
        };

        var message = JsonConvert.SerializeObject(notification);
        var tasks = _connections.Values
            .Where(c => c.WebSocket.State == WebSocketState.Open)
            .Select(c => SendMessageAsync(c, message))
            .ToList();

        await Task.WhenAll(tasks);
        _logger.LogInformation("Notified {Count} connections about {ListType} list change", tasks.Count, listType);
    }

    private async Task SendMessageAsync(WebSocketConnection connection, string message)
    {
        if (connection.WebSocket.State == WebSocketState.Open)
        {
            try
            {
                var buffer = Encoding.UTF8.GetBytes(message);
                await connection.WebSocket.SendAsync(
                    new ArraySegment<byte>(buffer),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message to connection {ConnectionId}", connection.Id);
            }
        }
    }

    private async Task RemoveConnectionAsync(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);

        foreach (var subscription in _resourceSubscriptions)
        {
            subscription.Value.Remove(connectionId);
        }

        _logger.LogInformation("WebSocket connection removed: {ConnectionId}", connectionId);
        await Task.CompletedTask;
    }
}

public class WebSocketConnection
{
    public string Id { get; }
    public WebSocket WebSocket { get; }

    public WebSocketConnection(string id, WebSocket webSocket)
    {
        Id = id;
        WebSocket = webSocket;
    }
}