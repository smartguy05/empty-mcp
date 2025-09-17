using System.Text.Json.Serialization;

namespace Mcp.Models.Notifications;

public record SubscriptionChanged(string Method, string? Id)
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; } = "2.0";
}