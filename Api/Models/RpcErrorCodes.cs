namespace Mcp.Models;

public static class RpcErrorCodes
{
    // Standard JSON-RPC 2.0 error codes
    public const int ParseError = -32700;
    public const int InvalidRequest = -32600;
    public const int MethodNotFound = -32601;
    public const int InvalidParams = -32602;
    public const int InternalError = -32603;

    // MCP-specific error codes
    public const int ToolNotFound = -32000;
    public const int ToolExecutionError = -32001;
    public const int ResourceNotFound = -32002;
    public const int ResourceAccessDenied = -32003;
    public const int PromptNotFound = -32004;
    public const int RateLimited = -32005;

    // Error messages
    public static readonly Dictionary<int, string> ErrorMessages = new()
    {
        { ParseError, "Parse error" },
        { InvalidRequest, "Invalid Request" },
        { MethodNotFound, "Method not found" },
        { InvalidParams, "Invalid params" },
        { InternalError, "Internal error" },
        { ToolNotFound, "Tool not found" },
        { ToolExecutionError, "Tool execution error" },
        { ResourceNotFound, "Resource not found" },
        { ResourceAccessDenied, "Resource access denied" },
        { PromptNotFound, "Prompt not found" },
        { RateLimited, "Rate limited" }
    };
}