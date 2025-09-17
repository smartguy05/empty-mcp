namespace Mcp.Models.Tools;

public class ToolParameters
{
    public string Type { get; set; } = "object";
    public required Dictionary<string, ToolProperty> Properties { get; set; }
    public IEnumerable<string> Required { get; set; } = [];
}