using Newtonsoft.Json.Linq;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace Mcp.Models;

[SwaggerSchema("JSON-RPC 2.0 request following MCP specification")]
public class RpcRequest
{
    [SwaggerSchema("JSON-RPC version (must be '2.0')")]
    [Required]
    public string Jsonrpc { get; set; } = "2.0";
    
    [SwaggerSchema("Request identifier for matching responses")]
    public string? Id { get; set; }
    
    [SwaggerSchema("Method name in format 'namespace/operation' (e.g., 'test/echo', 'tools/list')")]
    [Required]
    public string Method { get; set; } = string.Empty;
    
    [SwaggerSchema("Method parameters as JSON object")]
    public JObject? Params { get; set; }
}