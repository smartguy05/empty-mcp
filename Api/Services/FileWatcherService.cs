using System.Collections.Concurrent;
using Mcp.Models.FileWatcher;
using Mcp.Models.Interfaces;

namespace Mcp.Services;

public class FileWatcherService : IWatcherService
{
    private readonly INotificationHandler _notificationHandler;
    private readonly ConcurrentDictionary<string, WatcherSubscription> _subscriptions = new();
    private readonly SemaphoreSlim _subscriptionLock = new(1, 1);
    private bool _disposed;

    public FileWatcherService(INotificationHandler notificationHandler)
    {
        _notificationHandler = notificationHandler ?? throw new ArgumentNullException(nameof(notificationHandler));
    }

    public async Task<string> SubscribeToListAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"File not found: {filePath}");

        await _subscriptionLock.WaitAsync(cancellationToken);
        try
        {
            var subscriptionId = Guid.NewGuid().ToString();
            var directoryPath = Path.GetDirectoryName(filePath) ?? throw new DirectoryNotFoundException($"Cannot determine directory for file: {filePath}");
            var fileName = Path.GetFileName(filePath);

            var watcher = new FileSystemWatcher(directoryPath, fileName)
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.CreationTime,
                EnableRaisingEvents = true
            };

            var subscription = new WatcherSubscription
            {
                Id = subscriptionId,
                Watcher = watcher,
                WatchType = WatchType.File,
                Path = filePath,
                CancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
            };

            SetupWatcherEvents(subscription);
            _subscriptions[subscriptionId] = subscription;

            return subscriptionId;
        }
        finally
        {
            _subscriptionLock.Release();
        }
    }

    public async Task<string> SubscribeAsync(string folderPath, bool includeSubdirectories = true, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            throw new ArgumentException("Folder path cannot be null or empty", nameof(folderPath));

        if (!Directory.Exists(folderPath))
            throw new DirectoryNotFoundException($"Directory not found: {folderPath}");

        await _subscriptionLock.WaitAsync(cancellationToken);
        try
        {
            var subscriptionId = Guid.NewGuid().ToString();

            var watcher = new FileSystemWatcher(folderPath)
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.CreationTime | NotifyFilters.DirectoryName | NotifyFilters.FileName,
                IncludeSubdirectories = includeSubdirectories,
                EnableRaisingEvents = true
            };

            var subscription = new WatcherSubscription
            {
                Id = subscriptionId,
                Watcher = watcher,
                WatchType = WatchType.Folder,
                Path = folderPath,
                CancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
            };

            SetupWatcherEvents(subscription);
            _subscriptions[subscriptionId] = subscription;

            return subscriptionId;
        }
        finally
        {
            _subscriptionLock.Release();
        }
    }

    public async Task UnsubscribeAsync(string subscriptionId)
    {
        if (string.IsNullOrWhiteSpace(subscriptionId))
            return;

        await _subscriptionLock.WaitAsync();
        try
        {
            if (_subscriptions.TryRemove(subscriptionId, out var subscription))
            {
                await DisposeSubscriptionAsync(subscription);
            }
        }
        finally
        {
            _subscriptionLock.Release();
        }
    }

    public async Task UnsubscribeAllAsync()
    {
        await _subscriptionLock.WaitAsync();
        try
        {
            var subscriptions = _subscriptions.Values.ToList();
            _subscriptions.Clear();

            var tasks = subscriptions.Select(DisposeSubscriptionAsync);
            await Task.WhenAll(tasks);
        }
        finally
        {
            _subscriptionLock.Release();
        }
    }

    private void SetupWatcherEvents(WatcherSubscription subscription)
    {
        var watcher = subscription.Watcher;
        var cancellationToken = subscription.CancellationTokenSource.Token;

        watcher.Changed += async (sender, e) => await HandleFileSystemEventAsync(subscription, "changed", e, cancellationToken);
        watcher.Created += async (sender, e) => await HandleFileSystemEventAsync(subscription, "created", e, cancellationToken);
        watcher.Deleted += async (sender, e) => await HandleFileSystemEventAsync(subscription, "deleted", e, cancellationToken);
        watcher.Renamed += async (sender, e) => await HandleFileSystemRenamedEventAsync(subscription, e, cancellationToken);
        watcher.Error += (sender, e) => HandleFileSystemErrorEvent(subscription, e);
    }

    private async Task HandleFileSystemEventAsync(WatcherSubscription subscription, string eventType, FileSystemEventArgs e, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return;

        try
        {
            var notificationParams = new FileWatcherNotificationParams
            {
                SubscriptionId = subscription.Id,
                EventType = eventType,
                Path = e.FullPath,
                WatchType = subscription.WatchType.ToString().ToLower(),
                Timestamp = DateTime.UtcNow
            };

            await _notificationHandler.SendNotification("notifications/file_system_changed", notificationParams);
        }
        catch (Exception ex)
        {
            // Log the exception if logging is available, otherwise silently continue
            // In a production scenario, you might want to inject ILogger<FileWatcherService>
            Console.WriteLine($"Error handling file system event: {ex.Message}");
        }
    }

    private async Task HandleFileSystemRenamedEventAsync(WatcherSubscription subscription, RenamedEventArgs e, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return;

        try
        {
            var notificationParams = new FileWatcherRenamedNotificationParams
            {
                SubscriptionId = subscription.Id,
                EventType = "renamed",
                Path = e.FullPath,
                OldPath = e.OldFullPath,
                WatchType = subscription.WatchType.ToString().ToLower(),
                Timestamp = DateTime.UtcNow
            };

            await _notificationHandler.SendNotification("notifications/file_system_renamed", notificationParams);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling file system renamed event: {ex.Message}");
        }
    }

    private void HandleFileSystemErrorEvent(WatcherSubscription subscription, ErrorEventArgs e)
    {
        try
        {
            var notificationParams = new FileWatcherErrorNotificationParams
            {
                SubscriptionId = subscription.Id,
                EventType = "error",
                ErrorMessage = e.GetException().Message,
                WatchType = subscription.WatchType.ToString().ToLower(),
                Timestamp = DateTime.UtcNow
            };

            // Fire and forget for error notifications
            _ = Task.Run(async () => await _notificationHandler.SendNotification("notifications/file_system_error", notificationParams));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling file system error event: {ex.Message}");
        }
    }

    private static async Task DisposeSubscriptionAsync(WatcherSubscription subscription)
    {
        try
        {
            subscription.CancellationTokenSource.Cancel();
            subscription.Watcher?.Dispose();
            subscription.CancellationTokenSource?.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error disposing subscription {subscription.Id}: {ex.Message}");
        }

        await Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        // Synchronously dispose all subscriptions
        var subscriptions = _subscriptions.Values.ToList();
        _subscriptions.Clear();

        foreach (var subscription in subscriptions)
        {
            try
            {
                subscription.CancellationTokenSource.Cancel();
                subscription.Watcher?.Dispose();
                subscription.CancellationTokenSource?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error disposing subscription {subscription.Id}: {ex.Message}");
            }
        }

        _subscriptionLock?.Dispose();
    }
}
