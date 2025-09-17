namespace Mcp.Models.FileWatcher;

public record FileWatcherRenamedNotificationParams : FileWatcherNotificationParams
{
    public required string OldPath { get; init; }
}