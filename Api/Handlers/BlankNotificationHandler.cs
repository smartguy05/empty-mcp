using Mcp.Models;
using Microsoft.Extensions.Options;

namespace Mcp.Handlers;

public class BlankNotificationHandler(IOptions<NotificationsSettings> notificationsSettings)
    : NotificationHandlerBase(notificationsSettings)
{
    public override async ValueTask SendNotification<T>(string method, T notificationParams)
    {
        // do nothing
        await Task.Delay(0);
    }
}