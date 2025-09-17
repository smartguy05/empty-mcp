namespace Mcp.Models.ContentTypes;

public record ResourceContent
{
    public string Type => "resource";
    public ContentResource Resource { get; init; }

    public ResourceContent(ContentResource resource)
    {
        Resource = resource;
    }
}

public record ContentResource
{
    public required string Uri { get; init; }
    public string? Name { get; init; }
    public required string MimeType { get; init; }
    public string? Description { get; init; }
    public string? Text { get; init; }
    public string? Blob { get; init; }
}