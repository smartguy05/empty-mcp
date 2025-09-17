namespace Mcp.Models.Interfaces;

public interface IWatcherService : IDisposable
{
    /// <summary>
    /// Subscribe to file changes for a specific file
    /// </summary>
    /// <param name="filePath">Path to the file to watch</param>
    /// <param name="cancellationToken">Cancellation token to stop watching</param>
    /// <returns>Subscription ID that can be used to unsubscribe</returns>
    Task<string> SubscribeToListAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribe to folder changes
    /// </summary>
    /// <param name="folderPath">Path to the folder to watch</param>
    /// <param name="includeSubdirectories">Whether to watch subdirectories</param>
    /// <param name="cancellationToken">Cancellation token to stop watching</param>
    /// <returns>Subscription ID that can be used to unsubscribe</returns>
    Task<string> SubscribeAsync(string folderPath, bool includeSubdirectories = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Unsubscribe from file/folder watching
    /// </summary>
    /// <param name="subscriptionId">The subscription ID returned from Subscribe methods</param>
    Task UnsubscribeAsync(string subscriptionId);

    /// <summary>
    /// Unsubscribe all active subscriptions
    /// </summary>
    Task UnsubscribeAllAsync();
}
