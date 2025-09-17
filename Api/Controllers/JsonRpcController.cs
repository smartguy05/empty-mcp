using Microsoft.AspNetCore.Mvc;
using Mcp.Models;
using Mcp.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace Mcp.Controllers;

[ApiController]
[Route("api/[controller]")]
[SwaggerTag("JSON-RPC 2.0 endpoint for Model Context Protocol (MCP) operations")]
public class JsonRpcController : ControllerBase
{
    private readonly RpcDispatcher _dispatcher;
    private readonly ILogger<JsonRpcController> _logger;

    public JsonRpcController(RpcDispatcher dispatcher, ILogger<JsonRpcController> logger)
    {
        _dispatcher = dispatcher;
        _logger = logger;
    }

    [HttpPost]
    [SwaggerOperation(
        Summary = "Execute JSON-RPC 2.0 request",
        Description = "Processes MCP requests following JSON-RPC 2.0 specification. Supports namespaces: test, initialize, tools, resources, prompts.",
        OperationId = "ExecuteJsonRpcRequest"
    )]
    [SwaggerResponse(200, "JSON-RPC response", typeof(RpcResponse))]
    [SwaggerResponse(400, "Invalid request format")]
    [SwaggerResponse(500, "Internal server error")]
    public async Task<IActionResult> Post(
        [FromBody] 
        [SwaggerRequestBody("JSON-RPC 2.0 request body", Required = true)]
        RpcRequest request)
    {
        try
        {
            var response = await _dispatcher.DispatchAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in JSON-RPC controller");
            
            var errorResponse = new RpcResponse
            {
                Id = request?.Id,
                Error = new RpcError
                {
                    Code = RpcErrorCodes.InternalError,
                    Message = RpcErrorCodes.ErrorMessages[RpcErrorCodes.InternalError],
                    Data = ex.Message
                }
            };
            
            return Ok(errorResponse);
        }
    }
}