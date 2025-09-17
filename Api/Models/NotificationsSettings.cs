namespace Mcp.Models;

public class NotificationsSettings
{
    public ToolsNotificationSettings Tools { get; set; } = new();
    public ResourcesNotificationSettings Resources { get; set; } = new();
    public PromptsNotificationSettings Prompts { get; set; } = new();
}

public class ToolsNotificationSettings
{
    public bool ListChanged { get; set; }
    public bool Subscribe { get; set; }
}

public class ResourcesNotificationSettings
{
    public bool ListChanged { get; set; }
    public bool Subscribe { get; set; }
}

public class PromptsNotificationSettings
{
    public bool ListChanged { get; set; }
}