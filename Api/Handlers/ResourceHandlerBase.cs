using Mcp.Models.ContentTypes;
using Mcp.Models.Interfaces;

namespace Mcp.Handlers;

public abstract class ResourceHandlerBase: IResourceHandler
{
    public abstract List<ResourceContent> GetResourceList();
    public abstract ResourceContent GetResource(string uri);
    
    protected static string GetMimeType(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return extension switch
        {
            ".txt" => "text/plain",
            ".json" => "application/json",
            ".xml" => "application/xml",
            ".html" => "text/html",
            ".css" => "text/css",
            ".js" => "application/javascript",
            ".md" => "text/markdown",
            ".csv" => "text/csv",
            ".yml" or ".yaml" => "application/x-yaml",
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".svg" => "image/svg+xml",
            _ => "application/octet-stream"
        };
    }

    protected static bool IsImage(string mimeType)
    {
        switch (mimeType)
        {
            case "image/png":
            case "image/jpeg":
            case "image/gif":
            case "image/svg+xml":
                return true;
            default:
                return false;
        }
    }
}