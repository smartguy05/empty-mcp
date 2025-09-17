namespace Mcp.Models.ContentTypes;

public record TextContent(string Text)
{
    public string Type => "text";
}