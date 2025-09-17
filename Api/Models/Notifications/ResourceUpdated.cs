using System.Text.Json.Serialization;

namespace Mcp.Models.Notifications;

public record ResourceUpdated(string Method, ResourceUpdatedParams Params)
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; } = "2.0";
}

public record ResourceUpdatedParams
{
    public required string Uri { get; set; }
    public required ResourceUpdatedParams Params { get; set; }
}

public record ResourceUpdatedMeta
{
    [JsonPropertyName("timestamp")]
    public required string TimeStamp { get; set; }
    public required string ChangeType { get; set; }
    public required int Size { get; set; }
}