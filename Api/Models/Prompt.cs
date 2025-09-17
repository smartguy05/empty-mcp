namespace Mcp.Models;

public record Prompt
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public IEnumerable<PromptArgument>? Arguments { get; set; }
    public string? Content { get; set; }
}

public record PromptArgument
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public bool Required { get; set; }
}