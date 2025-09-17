using Microsoft.AspNetCore.Mvc;
using Mcp.Services;
using System.Net.WebSockets;

namespace Mcp.Controllers;

[Route("ws")]
public class WebSocketController : ControllerBase
{
    private readonly WebSocketConnectionManager _connectionManager;
    private readonly ILogger<WebSocketController> _logger;

    public WebSocketController(
        WebSocketConnectionManager connectionManager,
        ILogger<WebSocketController> logger)
    {
        _connectionManager = connectionManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task Get()
    {
        if (HttpContext.WebSockets.IsWebSocketRequest)
        {
            var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();
            var connectionId = Guid.NewGuid().ToString();
            
            _logger.LogInformation("WebSocket connection request accepted: {ConnectionId}", connectionId);
            await _connectionManager.HandleWebSocketAsync(webSocket, connectionId);
        }
        else
        {
            HttpContext.Response.StatusCode = 400;
            await HttpContext.Response.WriteAsync("WebSocket connection required");
        }
    }
}