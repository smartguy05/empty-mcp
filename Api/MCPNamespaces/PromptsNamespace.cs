using Mcp.Handlers;
using Mcp.Models;
using Mcp.Models.Interfaces;
using Mcp.Models.Tools;
using Mcp.Services;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace Mcp.MCPNamespaces;

public interface IPromptsNamespace
{
    Task<dynamic?> HandleAsync(string operation, JObject? parameters);
}

public class PromptsNamespace: NamespaceHandlerBase, IPromptsNamespace
{
    private readonly WebSocketConnectionManager _connectionManager;
    private readonly NotificationsSettings _notificationsSettings;
    private readonly IPromptHandler _promptHandler;

    public PromptsNamespace(
        ILogger<PromptsNamespace> logger, 
        WebSocketConnectionManager connectionManager,
        IOptions<NotificationsSettings> notificationsSettings,
        IPromptHandler promptHandler
        ): base(logger)
    {
        _promptHandler = promptHandler;
        _connectionManager = connectionManager;
        _notificationsSettings = notificationsSettings.Value;
    }

    public override Task<dynamic?> HandleAsync(string operation, JObject? parameters)
    {
        Logger.LogInformation("Prompts namespace handling operation: {Operation}", operation);

        return operation.ToLowerInvariant() switch
        {
            "list" => HandleListAsync(parameters),
            "get" => HandleGetAsync(parameters),
            _ => Task.FromResult<object>(CreateErrorResult(RpcErrorCodes.MethodNotFound, 
                $"Unknown operation in prompts namespace: {operation}"))
        };
    }

    protected override Task<dynamic?> HandleListAsync(JObject? parameters)
    {
        return Task.FromResult<dynamic?>(new
        {
            prompts = _promptHandler.GetPromptList()
        });
    }

    protected virtual async Task<dynamic?> HandleGetAsync(JObject? parameters)
    {
        var promptParameters = DeserializeJObject<McpParameters>(parameters);
        if (promptParameters is not null)
        {
            return _promptHandler.GetPrompt(promptParameters.Name, promptParameters.Arguments);
        }

        return await Task.FromResult<dynamic?>(CreateErrorResult(RpcErrorCodes.PromptNotFound, "Prompt not found"));
    }

    public virtual async Task TriggerListChangedAsync()
    {
        if (_notificationsSettings.Prompts.ListChanged)
        {
            await _connectionManager.NotifyListChangedAsync("prompts");
        }
    }
}