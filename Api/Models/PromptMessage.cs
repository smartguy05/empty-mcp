namespace Mcp.Models;

public record PromptResponse
{
    public required string Description { get; set; }
    public IEnumerable<PromptMessage> Messages { get; set; } = [];
}

public record PromptMessage
{
    public string Role { get; set; } = "user";
    public required PromptMessageContent Content { get; set; }
}

public record PromptMessageContent
{
    public string Type { get; set; } = "text";
    public required string Text { get; set; }
}