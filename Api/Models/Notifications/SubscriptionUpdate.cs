using System.Text.Json.Serialization;

namespace Mcp.Models.Notifications;

public record SubscriptionUpdate<T>(string Method, T Params)
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; } = "2.0";
}