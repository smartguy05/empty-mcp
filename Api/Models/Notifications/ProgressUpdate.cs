namespace Mcp.Models.Notifications;

public record ProgressUpdate(string Method) : ListChanged(Method)
{
    public required ProgressUpdateParams Params { get; init; }
}

public record ProgressUpdateParams
{
    public required string ProgressToken { get; init; }
    public int Progress { get; init; }
    public int Total { get; init; }
}