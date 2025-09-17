using Swashbuckle.AspNetCore.Annotations;

namespace Mcp.Models;

[SwaggerSchema("JSON-RPC 2.0 response")]
public record RpcResponse
{
    [SwaggerSchema("JSON-RPC version")]
    public string? Jsonrpc { get; set; } = "2.0";
    
    [SwaggerSchema("Request identifier matching the original request")]
    public string? Id { get; set; }
    
    [SwaggerSchema("Method execution result (present on success)")]
    public object? Result { get; set; }
    
    [SwaggerSchema("Error information (present on failure)")]
    public RpcError? Error { get; set; }
}