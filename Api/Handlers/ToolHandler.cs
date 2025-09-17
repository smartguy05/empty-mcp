using System.Reflection;
using Mcp.Models;
using Mcp.Models.Interfaces;
using Mcp.Models.Tools;

namespace Mcp.Handlers;

public class ToolHandler() : IToolHandler
{
    private static List<ToolDescription> _tools = [];
    private static Dictionary<string, Type> _toolsCache = new();

    public List<ToolDescription> GetToolList()
    {
        if (_tools.Count > 0)
        {
            return _tools;
        }
        
        var tools = new List<ToolDescription>();

        // Get all types in the current assembly
        var assembly = Assembly.GetExecutingAssembly();
        var serviceTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ToolServiceBase).IsAssignableFrom(t));

        foreach (var serviceType in serviceTypes)
        {
            try
            {
                // Create instance of the service
                var serviceInstance = Activator.CreateInstance(serviceType) as ToolServiceBase;
                if (serviceInstance != null)
                {
                    // Get tools from this service and add to the collection
                    var serviceTools = serviceInstance.GetTools();
                    foreach (var tool in serviceTools)
                    {
                        _toolsCache.TryAdd(tool.Name, serviceType);
                    }
                    tools.AddRange(serviceTools);
                }
            }
            catch (Exception ex)
            {
                // Log or handle service instantiation errors
                Console.Error.WriteLine($"Error instantiating service {serviceType.Name}: {ex.Message}");
            }
        }

        _tools = tools;
        return tools;
    }

    public Task<IToolResponse?> CallTool(string toolName, Dictionary<string, dynamic>? parameters)
    {
        if (_toolsCache.Count == 0)
        {
            GetToolList();
        }
        var serviceType =  _toolsCache[toolName];

        try
        {
            var serviceInstance = Activator.CreateInstance(serviceType) as IToolService;
            if (serviceInstance == null)
            {
                throw new Exception($"Could not create instance of {serviceType} for tool {toolName}");
            }

            var method = serviceType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(m => m.GetCustomAttribute<ToolAttribute>()?.ToolName == toolName);

            if (method is null)
            {
                throw new Exception($"Could not find method for {toolName} in {serviceType}");
            }
            
            return (Task<IToolResponse>)method.Invoke(serviceInstance, new object[] { parameters });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error calling tool {toolName} in service {serviceType.Name}: {ex.Message}");
        }

        return null;
    }
}