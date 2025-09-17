using Mcp.Handlers;
using Mcp.Models;
using Mcp.Models.Interfaces;
using Mcp.Models.Tools;
using Mcp.Services;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace Mcp.MCPNamespaces;

public interface IResourcesNamespace
{
    Task<dynamic?> HandleAsync(string operation, JObject? parameters);
}

public class ResourcesNamespace: NamespaceHandlerBase, IResourcesNamespace
{
    private readonly WebSocketConnectionManager _connectionManager;
    private readonly NotificationsSettings _notificationsSettings;
    private readonly IResourceHandler _resourceHandler;

    public ResourcesNamespace(
        ILogger<ResourcesNamespace> logger, 
        WebSocketConnectionManager connectionManager,
        IOptions<NotificationsSettings> notificationsSettings,
        IResourceHandler resourceHandler
        ): base(logger)
    {
        _resourceHandler = resourceHandler;
        _connectionManager = connectionManager;
        _notificationsSettings = notificationsSettings.Value;
    }

    public override Task<dynamic?> HandleAsync(string operation, JObject? parameters)
    {
        Logger.LogInformation("Resources namespace handling operation: {Operation}", operation);

        return operation.ToLowerInvariant() switch
        {
            "list" => HandleListAsync(parameters),
            "read" => HandleReadAsync(parameters),
            "subscribe" => HandleSubscribeAsync(parameters),
            _ => Task.FromResult(CreateErrorResult(RpcErrorCodes.MethodNotFound, 
                $"Unknown operation in resources namespace: {operation}"))
        };
    }

    protected override Task<dynamic?> HandleListAsync(JObject? parameters)
    {
        var result = _resourceHandler.GetResourceList();
        return Task.FromResult<dynamic?>(new
        {
            resources = result.Select(s => s.Resource).ToList()
        });
    }

    private async Task<dynamic?> HandleReadAsync(JObject? parameters)
    {
        var toolCall = DeserializeJObject<McpParameters>(parameters);
        if (toolCall?.Uri is not null)
        {
            var result = _resourceHandler.GetResource(toolCall.Uri);
            return new
            {
                contents = new [] { result.Resource }
            };
        }
        return await Task.FromResult<dynamic?>(CreateErrorResult(RpcErrorCodes.ResourceNotFound, "Resource not found"));
    }

    private Task<object> HandleSubscribeAsync(JObject? parameters)
    {
        if (!_notificationsSettings.Resources.Subscribe)
        {
            return Task.FromResult<object>(CreateErrorResult(RpcErrorCodes.MethodNotFound, 
                "Resource subscription is not enabled"));
        }

        var uri = parameters?["uri"]?.ToString();
        
        if (string.IsNullOrEmpty(uri))
        {
            return Task.FromResult<object>(CreateErrorResult(RpcErrorCodes.InvalidRequest, 
                "URI parameter is required for subscription"));
        }

        Logger.LogInformation("Resource subscription requested for URI: {Uri}", uri);
        
        return Task.FromResult<object>(new
        {
            subscribed = true,
            uri = uri
        });
    }

    public async Task TriggerResourceChangedAsync(string uri)
    {
        await _connectionManager.NotifyResourceChangedAsync(uri);
    }

    public async Task TriggerListChangedAsync()
    {
        if (_notificationsSettings.Resources.ListChanged)
        {
            await _connectionManager.NotifyListChangedAsync("resources");
        }
    }
}