using Mcp.Models;
using Mcp.Models.Interfaces;
using Newtonsoft.Json.Linq;

namespace Mcp.MCPNamespaces;

public class TestNamespace: INamespaceHandler
{
    private readonly ILogger<TestNamespace> _logger;

    public TestNamespace(ILogger<TestNamespace> logger)
    {
        _logger = logger;
    }

    public Task<object> HandleAsync(string operation, JObject? parameters)
    {
        _logger.LogInformation("Test service handling operation: {Operation}", operation);

        return operation.ToLowerInvariant() switch
        {
            "echo" => HandleEchoAsync(parameters),
            "ping" => HandlePingAsync(parameters),
            _ => Task.FromResult<object>(CreateErrorResult(RpcErrorCodes.MethodNotFound, 
                $"Unknown operation in test namespace: {operation}"))
        };
    }

    private Task<object> HandleEchoAsync(JObject? parameters)
    {
        var message = parameters?["message"]?.ToString() ?? "(empty)";
        
        _logger.LogInformation("Echo request received with message: {Message}", message);
        
        return Task.FromResult<object>(new
        {
            message = $"Received: {message}",
            timestamp = DateTime.UtcNow,
            operation = "echo"
        });
    }

    private Task<object> HandlePingAsync(JObject? parameters)
    {
        var clientId = parameters?["clientId"]?.ToString() ?? "unknown";
        
        return Task.FromResult<object>(new
        {
            message = "pong",
            clientId = clientId,
            serverTime = DateTime.UtcNow,
            operation = "ping"
        });
    }

    private static object CreateErrorResult(int code, string message)
    {
        return new RpcError
        {
            Code = code,
            Message = message
        };
    }
}