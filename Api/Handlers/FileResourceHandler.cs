using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Mcp.Models;
using Mcp.Models.ContentTypes;
using Mcp.Models.Interfaces;

namespace Mcp.Handlers;

public class FileResourceHandler : ResourceHandlerBase, IResourceHandler
{
    private readonly string _resourcesPath = GetResourcesPath();

    private static string GetResourcesPath()
    {
        // Try to find the Api project directory from the assembly location
        var assemblyDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? Directory.GetCurrentDirectory();
        
        // Check if we're running from StdioWrapper (common when launched by external tools)
        var possiblePaths = new[]
        {
            Path.Combine(assemblyDir, "Resources"), // Direct relative path
            Path.Combine(assemblyDir, "..", "Api", "Resources"), // From StdioWrapper to Api
            Path.Combine(assemblyDir, "..", "..", "Api", "Resources"), // From bin/Debug/net8.0 to Api
            Path.Combine(assemblyDir, "..", "..", "..", "Api", "Resources"), // From deeper nesting
            Path.Combine(Directory.GetCurrentDirectory(), "Api", "Resources"), // From solution root
            @"C:\Users\AnthonyJames\Documents\Code\mcp\Api\Resources", // Hardcoded fallback for debugging
        };

        foreach (var path in possiblePaths)
        {
            var fullPath = Path.GetFullPath(path);
            if (Directory.Exists(fullPath))
            {
                return fullPath;
            }
        }

        // Fallback to current directory + Resources
        return Path.Combine(Directory.GetCurrentDirectory(), "Resources");
    }

    public override List<ResourceContent> GetResourceList()
    {
        var resourceContents = new List<ResourceContent>();

        if (!Directory.Exists(_resourcesPath))
        {
            return resourceContents;
        }

        var files = Directory.GetFiles(_resourcesPath, "*", SearchOption.AllDirectories);

        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file);
            var relativePath = Path.GetRelativePath(_resourcesPath, file).Replace('\\', '/');
            var mimeType = GetMimeType(file);

            var contentResource = new ContentResource
            {
                Uri = $"file://resources/{relativePath}",
                Name = fileName,
                MimeType = mimeType,
                Description = $"Resource file: {fileName}"
            };

            resourceContents.Add(new ResourceContent(contentResource));
        }

        return resourceContents;
    }

    public override ResourceContent GetResource(string fileUri)
    {
        if (!Directory.Exists(_resourcesPath))
        {
            throw new FileNotFoundException("Resources directory not found");
        }

        var pattern = new Regex(@"file\:\/\/resources\/");
        var resourceName = Regex.Replace(fileUri, pattern.ToString(), string.Empty);
        var files = Directory.GetFiles(_resourcesPath, "*", SearchOption.AllDirectories);
        var file = files.FirstOrDefault(f => 
            Path.GetFileName(f).Equals(resourceName, StringComparison.OrdinalIgnoreCase) ||
            Path.GetRelativePath(_resourcesPath, f).Replace('\\', '/').Equals(resourceName, StringComparison.OrdinalIgnoreCase));

        if (file == null)
        {
            throw new FileNotFoundException($"Resource '{resourceName}' not found");
        }

        var fileName = Path.GetFileName(file);
        var mimeType = GetMimeType(file);

        string? text = null;
        string? blob = null;
        if (IsImage(mimeType))
        {
            var fileBytes = File.ReadAllBytes(file);
            var base64String = Convert.ToBase64String(fileBytes);
            blob = base64String;
        }
        else
        {
            text = File.ReadAllText(file, Encoding.UTF8);
        }

        var contentResource = new ContentResource
        {
            Uri = fileUri,
            MimeType = mimeType,
            Text = text,
            Blob = blob
        };

        return new ResourceContent(contentResource);
    }
}