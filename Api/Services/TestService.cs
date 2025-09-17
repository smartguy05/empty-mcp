using Mcp.Models;
using Mcp.Models.ContentTypes;
using Mcp.Models.Interfaces;
using Mcp.Models.Tools;

namespace Mcp.Services;

public interface ITestService
{
    Task<IToolResponse> Test(Dictionary<string, object>? parameters);
    List<ToolDescription> GetTools();
}

public class TestService: ToolServiceBase, ITestService
{
    [Tool(
        "test_function",
        "Use this tool to test if the connection is working and if your services are hooked up.",
        """
        {
          "type": "object",
          "properties": {
            "value": {
              "type": "string",
              "description": "The value to test."
            }
          },
          "required": ["value"]
        }
        """
    )]
    public async Task<IToolResponse> Test(Dictionary<string, object>? parameters)
    {
        if (parameters != null && parameters.TryGetValue("value", out var value))
        {
            if (value is string valString && !string.IsNullOrWhiteSpace(valString))
            {
                return new ToolResponse(true, result: new TextContent($"Successfully read supplied value: {value}"));
            }
        }
        
        await Task.Delay(0);
        return new ToolResponse(false, error: "Value is empty");
    }
}