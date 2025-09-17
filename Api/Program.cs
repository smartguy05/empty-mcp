using Mcp.Handlers;
using Mcp.Services;
using Mcp.MCPNamespaces;
using Mcp.Models;
using Mcp.Models.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
        options.SerializerSettings.DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Ignore;
    });

// Configure settings
builder.Services.Configure<NotificationsSettings>(
    builder.Configuration.GetSection("Notifications"));

// Add WebSocket support
builder.Services.AddSingleton<WebSocketConnectionManager>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "MCP Server API",
        Version = "v1",
        Description = @"Model Context Protocol (MCP) Server implementing JSON-RPC 2.0

**Supported Namespaces:**
- `test/*` - Testing functions (echo, ping)
- `initialize/*` - MCP initialization handshake  
- `tools/*` - Tool discovery and execution (stub)
- `resources/*` - Resource access (stub)
- `prompts/*` - Prompt templates (stub)

**Example Requests:**
- `test/echo` - Echo back a message
- `test/ping` - Simple ping/pong
- `initialize/initialize` - MCP handshake",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "MCP Server"
        }
    });
    
    // Configure to show request/response examples
    c.EnableAnnotations();
});

// Register MCP Handlers and Dispatcher
builder.Services.AddSingleton<RpcDispatcher>();
builder.Services.AddSingleton<IToolHandler, ToolHandler>();
builder.Services.AddSingleton<IResourceHandler, FileResourceHandler>();
builder.Services.AddSingleton<IPromptHandler, FilePromptHandler>();
builder.Services.AddSingleton<INotificationHandler, BlankNotificationHandler>();

// Register MCP namespace handlers  
builder.Services.AddSingleton<TestNamespace>();
builder.Services.AddSingleton<IToolsNamespace, ToolsNamespace>();
builder.Services.AddSingleton<IResourcesNamespace, ResourcesNamespace>();
builder.Services.AddSingleton<IPromptsNamespace, PromptsNamespace>();

// Register MCP Services
builder.Services.AddScoped<ITestService, TestService>();

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MCP Server API v1");
        c.RoutePrefix = "swagger"; // Serve Swagger UI at /swagger
        c.DocumentTitle = "MCP Server API Documentation";
    });
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseWebSockets();

app.UseAuthorization();

app.MapControllers();

app.Run();