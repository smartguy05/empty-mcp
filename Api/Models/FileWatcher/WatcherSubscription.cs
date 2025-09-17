namespace Mcp.Models.FileWatcher;

public record WatcherSubscription
{
    public required string Id { get; init; }
    public required FileSystemWatcher Watcher { get; init; }
    public required WatchType WatchType { get; init; }
    public required string Path { get; init; }
    public required CancellationTokenSource CancellationTokenSource { get; init; }
}