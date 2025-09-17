namespace Mcp.Models.Notifications;

public record LoggingMessage(string Method) : ListChanged(Method)
{
    public required LoggingMessageParams Params { get; init; }
}

public record LoggingMessageParams
{
    public required string Level { get; init; }
    public required string Logger { get; init; }
    public required string Data { get; init; }
}