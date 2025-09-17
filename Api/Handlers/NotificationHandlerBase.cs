using Mcp.Models;
using Mcp.Models.Interfaces;
using Microsoft.Extensions.Options;

namespace Mcp.Handlers;

public abstract class NotificationHandlerBase: INotificationHandler
{
    protected readonly bool IsToolsListChangedEnabled;
    protected readonly bool IsResourcesListChangedEnabled;
    protected readonly bool IsResourcesSubscribeEnabled;
    protected readonly bool IsPromptsListChangedEnabled;

    protected NotificationHandlerBase(IOptions<NotificationsSettings> notificationsSettings)
    {
        var notification = notificationsSettings.Value;
        IsToolsListChangedEnabled = notification.Tools.ListChanged;
        IsResourcesListChangedEnabled = notification.Resources.ListChanged;
        IsResourcesSubscribeEnabled = notification.Resources.Subscribe;
        IsPromptsListChangedEnabled = notification.Prompts.ListChanged;
    }

    public abstract ValueTask SendNotification<T>(string method, T notificationParams);
}