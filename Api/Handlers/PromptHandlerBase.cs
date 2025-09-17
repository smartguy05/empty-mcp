using System.Text.Json;
using System.Text.Json.Serialization;
using Mcp.Extensions;
using Mcp.Models;
using Mcp.Models.Interfaces;

namespace Mcp.Handlers;

public abstract class PromptHandlerBase: IPromptHandler
{
    protected readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonEnumConverterFactory() }
    };

    public abstract List<Prompt> GetPromptList(bool includeContent = false);

    public abstract PromptResponse? GetPrompt(string promptName, Dictionary<string, dynamic>? parameters);
}