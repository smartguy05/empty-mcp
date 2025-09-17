using Microsoft.AspNetCore.Mvc;
using Mcp.MCPNamespaces;
using Swashbuckle.AspNetCore.Annotations;

namespace Mcp.Controllers;

[ApiController]
[Route("api/[controller]")]
[SwaggerTag("Demo endpoints for testing WebSocket notifications")]
public class DemoController : ControllerBase
{
    private readonly ResourcesNamespace _resourcesNamespace;
    private readonly ToolsNamespace _toolsNamespace;
    private readonly PromptsNamespace _promptsNamespace;
    private readonly ILogger<DemoController> _logger;

    public DemoController(
        ResourcesNamespace resourcesNamespace,
        ToolsNamespace toolsNamespace,
        PromptsNamespace promptsNamespace,
        ILogger<DemoController> logger)
    {
        _resourcesNamespace = resourcesNamespace;
        _toolsNamespace = toolsNamespace;
        _promptsNamespace = promptsNamespace;
        _logger = logger;
    }

    [HttpPost("trigger-resource-changed/{uri}")]
    [SwaggerOperation(
        Summary = "Trigger resource changed notification",
        Description = "Sends a notification to WebSocket clients that a resource has changed"
    )]
    public async Task<IActionResult> TriggerResourceChanged(string uri)
    {
        _logger.LogInformation("Triggering resource changed notification for: {Uri}", uri);
        await _resourcesNamespace.TriggerResourceChangedAsync(uri);
        return Ok(new { message = $"Resource changed notification sent for {uri}" });
    }

    [HttpPost("trigger-resources-list-changed")]
    [SwaggerOperation(
        Summary = "Trigger resources list changed notification",
        Description = "Sends a notification to WebSocket clients that the resources list has changed"
    )]
    public async Task<IActionResult> TriggerResourcesListChanged()
    {
        _logger.LogInformation("Triggering resources list changed notification");
        await _resourcesNamespace.TriggerListChangedAsync();
        return Ok(new { message = "Resources list changed notification sent" });
    }

    [HttpPost("trigger-tools-list-changed")]
    [SwaggerOperation(
        Summary = "Trigger tools list changed notification",
        Description = "Sends a notification to WebSocket clients that the tools list has changed"
    )]
    public async Task<IActionResult> TriggerToolsListChanged()
    {
        _logger.LogInformation("Triggering tools list changed notification");
        await _toolsNamespace.TriggerListChangedAsync();
        return Ok(new { message = "Tools list changed notification sent" });
    }

    [HttpPost("trigger-prompts-list-changed")]
    [SwaggerOperation(
        Summary = "Trigger prompts list changed notification", 
        Description = "Sends a notification to WebSocket clients that the prompts list has changed"
    )]
    public async Task<IActionResult> TriggerPromptsListChanged()
    {
        _logger.LogInformation("Triggering prompts list changed notification");
        await _promptsNamespace.TriggerListChangedAsync();
        return Ok(new { message = "Prompts list changed notification sent" });
    }
}