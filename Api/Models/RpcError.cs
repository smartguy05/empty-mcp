using Swashbuckle.AspNetCore.Annotations;

namespace Mcp.Models;

[SwaggerSchema("JSON-RPC 2.0 error object")]
public class RpcError
{
    [SwaggerSchema("Error code (standard JSON-RPC or MCP-specific)")]
    public int Code { get; set; }
    
    [SwaggerSchema("Human-readable error message")]
    public string Message { get; set; } = string.Empty;
    
    [SwaggerSchema("Additional error data")]
    public object? Data { get; set; }
}