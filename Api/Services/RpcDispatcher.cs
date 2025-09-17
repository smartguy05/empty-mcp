using Mcp.MCPNamespaces;
using Mcp.Models;
using Mcp.Models.Interfaces;
using Microsoft.Extensions.Options;

namespace Mcp.Services;

public class RpcDispatcher
{
    private readonly IServiceProvider _services;
    private readonly ILogger<RpcDispatcher> _logger;
    private readonly IConfiguration _configuration;
    private readonly NotificationsSettings _notificationsSettings;

    public RpcDispatcher(
        IServiceProvider services, 
        ILogger<RpcDispatcher> logger, 
        IConfiguration configuration,
        IOptions<NotificationsSettings> notificationsSettings
    )
    {
        _configuration = configuration;
        _services = services;
        _logger = logger;
        _notificationsSettings = notificationsSettings.Value;
    }

    public async Task<RpcResponse> DispatchAsync(RpcRequest request)
    {
        var response = new RpcResponse { Jsonrpc = "2.0", Id = request.Id };

        if (!ValidateRequest(request, out var error))
        {
            response.Error = CreateError(RpcErrorCodes.InvalidRequest, error);
            return response;
        }
        
        var parts = request.Method.Split('/', 2);
        var namespaceName = parts[0];
        var operation = parts.Length > 1 ? parts[1] : parts[0];

        try
        {
            switch (namespaceName.ToLowerInvariant())
            {
                case "initialize":
                    if (operation == "initialize")
                    {
                        response.Result = new
                        {
                            protocolVersion = "2025-06-18",
                            capabilities = new
                            {
                                // logging = new {},
                                tools = new { listChanged = _notificationsSettings.Tools.ListChanged },
                                resources = new {
                                    subscribe = _notificationsSettings.Resources.Subscribe,
                                    listChanged = _notificationsSettings.Resources.ListChanged
                                },
                                prompts = new { listChanged = _notificationsSettings.Prompts.ListChanged },
                                // progress = new {},
                                // experimental = new {}
                            },
                            serverInfo = new
                            {
                                name = _configuration["ServerName"],
                                version = "1.0.0"
                            },
                            instructions = _configuration["ServerInstructions"]
                        };
                    }
                    else
                    {
                        response.Error = CreateError(RpcErrorCodes.MethodNotFound, $"Unknown operation: {operation}");
                    }
                    break;
                case "test":
                case "tools":
                case "resources":
                case "prompts":
                    var namespaceHandler = GetNamespaceHandler(namespaceName.ToLowerInvariant());
                    var result = await namespaceHandler.HandleAsync(operation, request.Params);

                    // Check if result is an error object and handle it properly
                    if (result is RpcError rpcError)
                    {
                        response.Error = rpcError;
                    }
                    else
                    {
                        response.Result = result;
                    }
                    break;
                case "sampling":
                case "notifications":
                    // todo: implement notifications, if enabled in settings
                    // Stub implementations - return "not implemented" for now
                    response.Error = CreateError(RpcErrorCodes.MethodNotFound, $"Namespace '{namespaceName}' not yet implemented");
                    break;
                default:
                    response.Error = CreateError(RpcErrorCodes.MethodNotFound, $"Unknown namespace: {namespaceName}");
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error dispatching method {Method}", request.Method);
            response.Error = CreateError(RpcErrorCodes.InternalError, "Internal server error", ex.Message);
        }

        return response;
    }

    private static RpcError CreateError(int code, string message, object? data = null)
    {
        return new RpcError
        {
            Code = code,
            Message = message,
            Data = data
        };
    }

    private bool ValidateRequest(RpcRequest request, out string errorMessage)
    {
        errorMessage = string.Empty;
        
        // Validate JSON-RPC format
        if (request.Jsonrpc != "2.0")
        {
            errorMessage = "Invalid JSON-RPC version";
        }

        if (string.IsNullOrWhiteSpace(request.Method))
        {
            errorMessage = "Method is required";
        }

        // Parse method name (namespace/operation format for most methods, but some like 'initialize' are standalone)
        // Allow both 'namespace/operation' and standalone methods like 'initialize'
        return string.IsNullOrWhiteSpace(errorMessage);
    }

    private INamespaceHandler GetNamespaceHandler(string namespaceName)
    {
        return namespaceName switch
        {
            "test" => _services.GetService<TestNamespace>() as INamespaceHandler ?? throw new Exception("TestNamespace service not registered"),
            "tools" => _services.GetService<IToolsNamespace>() as INamespaceHandler ?? throw new Exception("ToolsNamespace service not registered"),
            "resources" => _services.GetService<IResourcesNamespace>() as INamespaceHandler ?? throw new Exception("ResourcesNamespace service not registered"),
            "prompts" => _services.GetService<IPromptsNamespace>() as INamespaceHandler ?? throw new Exception("PromptsNamespace service not registered"),
            _ => throw new Exception("Invalid namespace name supplied")
        };
    }
}