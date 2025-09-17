namespace Mcp.Models.FileWatcher;

public record FileWatcherNotificationParams
{
    public required string SubscriptionId { get; init; }
    public required string EventType { get; init; }
    public required string Path { get; init; }
    public required string WatchType { get; init; }
    public DateTime Timestamp { get; init; }
}