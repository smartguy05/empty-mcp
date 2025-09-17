using System.Text.Json.Serialization;

namespace Mcp.Models.Notifications;

public record ListChanged(string Method)
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; } = "2.0";
}