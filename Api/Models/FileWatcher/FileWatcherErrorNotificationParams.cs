namespace Mcp.Models.FileWatcher;

public record FileWatcherErrorNotificationParams
{
    public required string SubscriptionId { get; init; }
    public required string EventType { get; init; }
    public required string ErrorMessage { get; init; }
    public required string WatchType { get; init; }
    public DateTime Timestamp { get; init; }
}