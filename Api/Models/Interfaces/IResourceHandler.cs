using Mcp.Models.ContentTypes;

namespace Mcp.Models.Interfaces;

public interface IResourceHandler
{
    public List<ResourceContent> GetResourceList();
    public ResourceContent GetResource(string uri);
}