namespace Mcp.Models.Interfaces;

public interface IPromptHandler
{
    public List<Prompt> GetPromptList(bool includeContent = false);
    public PromptResponse? GetPrompt(string promptName, Dictionary<string, dynamic>? parameters);
}