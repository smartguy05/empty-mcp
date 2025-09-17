using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mcp.Extensions;
using Mcp.Models.Interfaces;
using Mcp.Models.Tools;

namespace Mcp.Models;

public interface IToolService
{
    List<ToolDescription> GetTools();
}

public abstract class ToolServiceBase : IToolService
{
    protected readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonEnumConverterFactory() }
    };
    
    public List<ToolDescription> GetTools()
    {
        var methods = GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(m => m.ReturnType == typeof(Task<IToolResponse>))
            .Where(m => m.GetParameters().Length == 1 && 
                        m.GetParameters()[0].ParameterType == typeof(Dictionary<string, object>));
        var tools = new List<ToolDescription>();
        
        foreach (var method in methods)
        {
            var attribute = method.GetCustomAttribute<ToolAttribute>();
            if (attribute != null)
            {
                var toolName = attribute.ToolName;
                var toolDescription = attribute.ToolDescription;
                var toolParametersString = attribute.ToolParameters;
                ToolParameters? functionParameters = null;
                if (!string.IsNullOrWhiteSpace(toolParametersString))
                {
                    functionParameters = JsonSerializer.Deserialize<ToolParameters>(toolParametersString, JsonSerializerOptions);
                }
                
                tools.Add(new()
                {
                    Name = toolName,
                    Description = toolDescription,
                    InputSchema = functionParameters
                });
            }
        }
        return tools;
    }
}