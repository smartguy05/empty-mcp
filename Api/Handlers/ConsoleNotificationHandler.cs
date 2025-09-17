using Mcp.Models;
using Mcp.Models.Notifications;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Mcp.Handlers;

public interface IConsoleNotificationHandler
{
    ValueTask SendNotification<T>(string method, T notificationParams);
}

public class ConsoleNotificationHandler(IOptions<NotificationsSettings> notificationsSettings)
    : NotificationHandlerBase(notificationsSettings), IConsoleNotificationHandler
{
    public override async ValueTask SendNotification<T>(string method, T notificationParams)
    {
        var formattedMethod = method.ToLower().Replace("notifications/", string.Empty);
        var json = string.Empty;
        switch (formattedMethod)
        {
            case "tools/list_changed" when IsToolsListChangedEnabled:
            case "resources/list_changed" when IsResourcesListChangedEnabled:
            case "prompts/list_changed" when IsPromptsListChangedEnabled:
                json = JsonConvert.SerializeObject(new ListChanged(method));
                break;
            case "resources/subscribe" when IsResourcesSubscribeEnabled:
                json = JsonConvert.SerializeObject(new SubscriptionUpdate<T>(method, notificationParams));
                break;
        }
        
        if (!string.IsNullOrWhiteSpace(json))
        {
            await Console.Out.WriteLineAsync(json);
            await Console.Out.FlushAsync();
        }
    }
}