namespace Mcp.Models.Tools;

public record McpParameters
{
    public required string Name { get; init; }
    public Dictionary<string, dynamic>? Arguments { get; set; }
    public string? Uri { get; set; }
}