
namespace Mcp.Models.Tools;

public record ToolDescription
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public ToolParameters? InputSchema { get; init; }
}