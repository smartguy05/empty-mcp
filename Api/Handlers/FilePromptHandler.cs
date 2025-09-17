using System.Reflection;
using System.Text;
using System.Text.Json;
using Mcp.Handlers;
using Mcp.Models;
using Mcp.Models.Interfaces;

namespace Mcp.Services;

public class FilePromptHandler : PromptHandlerBase
{
    private readonly string _promptsPath = GetPromptsPath();

    private static string GetPromptsPath()
    {
        // Try to find the Api project directory from the assembly location
        var assemblyDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? Directory.GetCurrentDirectory();
        
        // Check if we're running from StdioWrapper (common when launched by external tools)
        var possiblePaths = new[]
        {
            Path.Combine(assemblyDir, "Prompts"), // Direct relative path
            Path.Combine(assemblyDir, "..", "Api", "Prompts"), // From StdioWrapper to Api
            Path.Combine(assemblyDir, "..", "..", "Api", "Prompts"), // From bin/Debug/net8.0 to Api
            Path.Combine(Directory.GetCurrentDirectory(), "Api", "Prompts"), // From solution root
        };

        foreach (var path in possiblePaths)
        {
            if (Directory.Exists(path))
            {
                return Path.GetFullPath(path);
            }
        }

        // Fallback to current directory + Prompts
        return Path.Combine(Directory.GetCurrentDirectory(), "Prompts");
    }
    
    public override List<Prompt> GetPromptList(bool includeContent = false)
    {
        if (!Directory.Exists(_promptsPath))
        {
            return [];
        }
        
        var files = Directory.GetFiles(_promptsPath, "*.json", SearchOption.AllDirectories);
        var prompts = new List<Prompt>();
        foreach (var file in files)
        {
            var fileContent = File.ReadAllText(file, Encoding.UTF8);
            if (!string.IsNullOrWhiteSpace(fileContent))
            {
                var prompt = JsonSerializer.Deserialize<Prompt>(fileContent, JsonSerializerOptions);
                if (prompt is not null)
                {
                    prompts.Add(prompt);
                }
            }
        }

        if (includeContent)
        {
            return prompts;
        }
        return prompts.Select(s => new Prompt
        {
            Name = s.Name,
            Description = s.Description,
            Arguments = s.Arguments
        }).ToList();
    }

    public override PromptResponse? GetPrompt(string promptName, Dictionary<string, dynamic>? parameters)
    {
        var prompts = GetPromptList(true);
        var prompt = prompts.FirstOrDefault(x => string.Equals(x.Name, promptName, StringComparison.OrdinalIgnoreCase));
        if (prompt is not null)
        {
            var promptText = prompt.Content;
            if (!string.IsNullOrWhiteSpace(promptText) && prompt.Arguments is not null && prompt.Arguments.Any())
            {
                if (parameters is null || parameters.Count == 0)
                {
                    return null;
                }
                
                var requiredParamsPresent = prompt.Arguments
                    .Where(w => w.Required)
                    .All(x => parameters.ContainsKey(x.Name));
                if (!requiredParamsPresent)
                {
                    return null;
                }
                
                foreach (var arg in prompt.Arguments)
                {
                    promptText = promptText.Replace($"{{{{{arg.Name}}}}}", parameters.TryGetValue(arg.Name, out var value) 
                        ? (string?)value : string.Empty);
                }
            }

            var promptMessage = new PromptMessage
            {
                Content = new PromptMessageContent
                {
                    Text = promptText ?? string.Empty
                }
            };
            return new PromptResponse
            {
                Description = prompt.Description,
                Messages = [promptMessage]
            };
        }

        return null;
    }
}