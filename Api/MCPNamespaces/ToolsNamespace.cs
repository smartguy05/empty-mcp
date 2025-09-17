using Mcp.Handlers;
using Mcp.Models;
using Mcp.Models.Interfaces;
using Mcp.Models.Tools;
using Mcp.Services;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace Mcp.MCPNamespaces;

public interface IToolsNamespace
{
    Task<dynamic?> HandleAsync(string operation, JObject? parameters);
}

public class ToolsNamespace: NamespaceHandlerBase, IToolsNamespace
{
    private readonly WebSocketConnectionManager _connectionManager;
    private readonly NotificationsSettings _notificationsSettings;
    private readonly IToolHandler _toolHandler;

    public ToolsNamespace(
        ILogger<ToolsNamespace> logger, 
        WebSocketConnectionManager connectionManager,
        IOptions<NotificationsSettings> notificationsSettings,
        IToolHandler toolHandler
        ): base(logger)
    {
        _toolHandler = toolHandler;
        _connectionManager = connectionManager;
        _notificationsSettings = notificationsSettings.Value;
    }

    public override Task<dynamic?> HandleAsync(string operation, JObject? parameters)
    {
        Logger.LogInformation("Tools namespace handling operation: {Operation}", operation);

        return operation.ToLowerInvariant() switch
        {
            "list" => HandleListAsync(parameters),
            "call" => HandleCallAsync(parameters),
            _ => Task.FromResult(CreateErrorResult(RpcErrorCodes.MethodNotFound, 
                $"Unknown operation in tools namespace: {operation}"))
        };
    }

    protected override Task<dynamic?> HandleListAsync(JObject? parameters)
    {
        var tools = _toolHandler.GetToolList();
        var toolDict = new Dictionary<string, object> { { "tools", tools } };
        
        return Task.FromResult<dynamic?>(toolDict);
    }

    private async Task<dynamic?> HandleCallAsync(JObject? parameters)
    {
        var toolCall = DeserializeJObject<McpParameters>(parameters);
        if (toolCall is not null)
        {
            try
            {
                var result = await _toolHandler.CallTool(toolCall.Name, toolCall.Arguments);
                if (result is not null && result.Success && result.Result is not null)
                {
                    dynamic[] Content = result.Result is Array ? result.Result : [result.Result];
                    return new
                    {
                        Content,
                        IsError = false
                    };
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to parse arguments for tool: {ToolName}", toolCall.Name);
                return Task.FromResult(CreateErrorResult(RpcErrorCodes.InvalidParams, 
                    "Invalid arguments format"));
            }
        }
        return Task.FromResult(CreateErrorResult(RpcErrorCodes.InvalidParams, 
            "Invalid arguments format"));
    }

    public async Task TriggerListChangedAsync()
    {
        if (_notificationsSettings.Tools.ListChanged)
        {
            await _connectionManager.NotifyListChangedAsync("tools");
        }
    }
}