namespace Mcp.Models;

public class ToolAttribute: Attribute
{
    public string? ToolName { get; private set; }
    public string? ToolDescription { get; private set; }
    public string? ToolParameters { get; private set; }
    
    public ToolAttribute(string? toolName, string? toolDescription, string? toolParameters = null)
    {
        ToolName = toolName?.Trim() == string.Empty ? null: toolName;
        ToolDescription = toolDescription?.Trim() == string.Empty ? null: toolDescription;
        ToolParameters = toolParameters?.Trim() == string.Empty ? null: toolParameters;
    }
}