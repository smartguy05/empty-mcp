namespace Mcp.Models.Tools;

public class ToolProperty
{
    public required string Type { get; set; }
    public required string Description { get; set; }
    public int? MaxLength { get; set; }
    public IEnumerable<string>? Enum { get; set; }
    public Dictionary<string, dynamic>? Items { get; set; }
}