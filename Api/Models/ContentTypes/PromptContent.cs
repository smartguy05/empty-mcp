namespace Mcp.Models.ContentTypes;

public record PromptContent
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public IEnumerable<PromptArgument> Arguments { get; set; } = [];
}

public record PromptArgument
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public bool Required { get; init; }
}