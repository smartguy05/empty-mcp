using System.Text.Json.Serialization;
using Mcp.Models.Interfaces;

namespace Mcp.Models;

public class ToolResponse: IToolResponse
{
    public bool Success { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string? Error { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public dynamic? Result { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public List<string> Messages { get; set; }
    
    public ToolResponse(bool success, object? result = null, string? error = null, List<string>? messages = null)
    {
        Success = success;
        Error = error;
        Result = result;
        Messages = messages ?? new();
    }
}