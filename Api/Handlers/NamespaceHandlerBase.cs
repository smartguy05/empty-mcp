using System.Text.Json;
using Mcp.Models;
using Mcp.Models.Interfaces;
using Newtonsoft.Json.Linq;

namespace Mcp.Handlers;

public abstract class NamespaceHandlerBase(ILogger logger) : INamespaceHandler
{
    protected readonly ILogger Logger = logger;

    public abstract Task<dynamic?> HandleAsync(string operation, JObject? parameters);

    protected abstract Task<dynamic?> HandleListAsync(JObject? parameters);
    protected static object CreateErrorResult(int code, string message)
    {
        return new RpcError
        {
            Code = code,
            Message = message
        };
    }
    
    protected T? DeserializeJObject<T>(JToken? jObject) where T : class
    {
        if (jObject == null)
            return null;

        try
        {
            return jObject.ToObject<T>();
        }
        catch (JsonException ex)
        {
            Logger.LogError(ex, "Failed to deserialize JObject to {Type}", typeof(T).Name);
            return null;
        }
    }
}