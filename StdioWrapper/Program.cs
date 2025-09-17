using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mcp.MCPNamespaces;
using Mcp.Models;
using Mcp.Models.Interfaces;
using Mcp.Services;
using Newtonsoft.Json;
using System.Text;
using Mcp.Handlers;

namespace StdioWrapper;

class Program
{
    private static IServiceProvider? _serviceProvider;
    private static readonly CancellationTokenSource CancellationTokenSource = new();

    static async Task Main(string[] args)
    {
        try
        {
            // Redirect any unexpected console output to stderr to keep stdout clean for JSON-RPC
            var originalOut = Console.Out;
            var jsonOnlyOut = originalOut;

            // Set up configuration
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true)
                .Build();

            // Set up dependency injection
            var services = new ServiceCollection();
            ConfigureServices(services, configuration);
            _serviceProvider = services.BuildServiceProvider();

            // Set up console encoding
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            var rpcDispatcher = _serviceProvider.GetRequiredService<RpcDispatcher>();

            // Set up graceful shutdown on Ctrl+C
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                CancellationTokenSource.Cancel();
            };

            // await Console.Error.WriteLineAsync("About to start RunStdioLoop...");

            // Main communication loop
            await RunStdioLoop(rpcDispatcher, jsonOnlyOut, CancellationTokenSource.Token);

            await Console.Error.WriteLineAsync("RunStdioLoop completed normally");
        }
        catch (Exception ex)
        {
            // Write error to stderr so it doesn't interfere with JSON-RPC communication
            await Console.Error.WriteLineAsync($"Fatal error in Main: {ex.Message}");
            await Console.Error.WriteLineAsync($"Stack trace: {ex.StackTrace}");
            Environment.Exit(1);
        }
        finally
        {
            await Console.Error.WriteLineAsync("Main method finalizing");
        }
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Add logging with console output to stderr to prevent stdout interference
        services.AddLogging(builder =>
        {
            builder.SetMinimumLevel(LogLevel.Information);
            builder.AddConsole(options =>
            {
                // Configure console logging to use stderr instead of stdout
                // This prevents interference with JSON-RPC communication on stdout
                options.LogToStandardErrorThreshold = LogLevel.Trace;
            });
        });

        services.AddSingleton(configuration);
        services.Configure<NotificationsSettings>(configuration.GetSection("Notifications"));

        // Add MCP services
        services.AddSingleton<INotificationHandler, ConsoleNotificationHandler>();
        services.AddSingleton<IWatcherService, FileWatcherService>();
        
        services.AddScoped<RpcDispatcher>();
        services.AddScoped<IToolHandler, ToolHandler>();
        services.AddScoped<TestNamespace>();
        services.AddScoped<WebSocketConnectionManager>(); 
        services.AddScoped<IToolsNamespace, ToolsNamespace>();
        services.AddScoped<IResourcesNamespace, ResourcesNamespace>();
        services.AddScoped<IPromptsNamespace, PromptsNamespace>();
        services.AddScoped<IResourceHandler, FileResourceHandler>();
        services.AddScoped<IPromptHandler, FilePromptHandler>();

        // Add test service
        services.AddScoped<TestService>();
    }

    private static async Task RunStdioLoop(RpcDispatcher rpcDispatcher, TextWriter stdout, CancellationToken cancellationToken)
    {
        var jsonSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            Formatting = Formatting.None,
            ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
        };

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var line = Console.In.ReadLine();

                    if (string.IsNullOrWhiteSpace(line))
                    {
                        // EOF received, but don't exit - keep waiting
                        await Task.Delay(200, cancellationToken);
                        continue;
                    }

                    var trimmedLine = line.Trim();

                    var shouldShutdown = await ProcessRequest(trimmedLine, rpcDispatcher, jsonSettings, stdout);

                    if (shouldShutdown)
                    {
                        await Console.Error.WriteLineAsync("Shutdown requested, exiting loop");
                        break;
                    }
                }
                catch (OperationCanceledException)
                {
                    await Console.Error.WriteLineAsync("Operation cancelled");
                    break;
                }
                catch (Exception ex)
                {
                    await Console.Error.WriteLineAsync($"Error in stdio loop iteration: {ex.Message}");
                    await Console.Error.WriteLineAsync($"Stack trace: {ex.StackTrace}");
                    await WriteError("Internal error", -32603, ex.Message, null, jsonSettings, stdout);
                    await Console.Error.WriteLineAsync("Continuing after error...");
                }
            }
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Fatal error in stdio loop: {ex.Message}");
            await Console.Error.WriteLineAsync($"Fatal error stack trace: {ex.StackTrace}");
            await WriteError("Fatal server error", -32603, ex.Message, null, jsonSettings, stdout);
        }

        await Console.Error.WriteLineAsync("MCP Stdio loop ended");
    }

    private static async Task<bool> ProcessRequest(string line, RpcDispatcher rpcDispatcher, JsonSerializerSettings jsonSettings, TextWriter stdout)
    {
        RpcRequest? request = null;
        try
        {
            request = JsonConvert.DeserializeObject<RpcRequest>(line);
            if (request == null)
            {
                await WriteError("Invalid JSON-RPC request", -32700, null, null, jsonSettings, stdout);
                return false;
            }

            if (request.Method == "shutdown" || 
                request.Method == "initialize/shutdown" || 
                request.Method == "initialize/exit")
            {
                await Console.Error.WriteLineAsync("Shutdown command received");

                // Send success response for shutdown
                var shutdownResponse = new RpcResponse
                {
                    Jsonrpc = "2.0",
                    Id = request.Id,
                    Result = new { }
                };

                var shutdownJson = JsonConvert.SerializeObject(shutdownResponse, jsonSettings);
                await stdout.WriteLineAsync(shutdownJson);
                await stdout.FlushAsync();

                return true; // Signal shutdown
            }

            // Handle notifications (no response needed)
            if (string.IsNullOrEmpty(request.Id) && request.Method.EndsWith("initialized"))
            {
                await Console.Error.WriteLineAsync("Received initialized notification");
                return false;
            }

            if (request.Method == "initialize")
            {
                request.Method = "initialize/initialize";
            }

            var response = await rpcDispatcher.DispatchAsync(request);

            var responseJson = JsonConvert.SerializeObject(response, jsonSettings);
            await stdout.WriteLineAsync(responseJson);
            await stdout.FlushAsync();


            return false; // Continue running
        }
        catch (JsonException ex)
        {
            await Console.Error.WriteLineAsync($"JSON parsing error: {ex.Message}");
            await WriteError("Parse error", -32700, ex.Message, request?.Id, jsonSettings, stdout);
            return false;
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Request processing error: {ex.Message}");
            await WriteError("Internal error", -32603, ex.Message, request?.Id, jsonSettings, stdout);
            return false;
        }
    }

    private static async Task WriteError(string message, int code, object? data, string? requestId, JsonSerializerSettings jsonSettings, TextWriter stdout)
    {
        try
        {
            var errorResponse = new RpcResponse
            {
                Jsonrpc = "2.0",
                Id = requestId,
                Error = new RpcError
                {
                    Code = code,
                    Message = message,
                    Data = data
                }
            };

            var json = JsonConvert.SerializeObject(errorResponse, jsonSettings);
            await stdout.WriteLineAsync(json);
            await stdout.FlushAsync();
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Failed to write error response: {ex.Message}");
        }
    }
}
