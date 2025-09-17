using Newtonsoft.Json.Linq;

namespace Mcp.Models.Interfaces;

public interface INamespaceHandler
{
    public Task<dynamic?> HandleAsync(string operation, JObject? parameters);
}