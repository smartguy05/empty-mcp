using Mcp.Models.Tools;

namespace Mcp.Models.Interfaces;

public interface IToolHandler
{
    List<ToolDescription> GetToolList();
    Task<IToolResponse?> CallTool(string toolName, Dictionary<string, dynamic>? parameters);
}