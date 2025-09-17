namespace Mcp.Models.Interfaces;

public interface INotificationHandler
{
    public ValueTask SendNotification<T>(string method, T notificationParams);
}