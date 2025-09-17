# 🧾 MCP Server Starter – Developer Task List (C# / .NET 6+)

---

## 📁 Phase 1: Project Initialization & Base Setup

### ✅ Task 1.1: Setup .NET Web API Project
- **Command**:  
  ```bash
  dotnet new webapi -n McpServerStarter
  ```
- Remove `WeatherForecast` boilerplate.

### ✅ Task 1.2: Configure Project Dependencies
- Install necessary packages:
  ```bash
  dotnet add package Newtonsoft.Json
  ```
- Configure JSON to allow camelCase, default values, ignore nulls.

### ✅ Task 1.3: Setup Folder Structure
Create the following:
- `Models/`
- `Services/`
- `Controllers/`
- `MCPNamespaces/`

_Note: Clean separation supports easy extensibility._

---

## 📦 Phase 2: Implement JSON-RPC Infrastructure

### ✅ Task 2.1: Define JSON-RPC Models

Create `RpcRequest.cs`:
```csharp
public class RpcRequest
{
    public string Jsonrpc { get; set; } = "2.0";
    public string Id { get; set; }
    public string Method { get; set; }
    public JObject Params { get; set; }
}
```

Create `RpcResponse.cs` & `RpcError.cs`

```csharp
public class RpcResponse
{
    public string Jsonrpc { get; set; } = "2.0";
    public string Id { get; set; }
    public object Result { get; set; }
    public RpcError Error { get; set; }
}

public class RpcError
{
    public int Code { get; set; }
    public string Message { get; set; }
    public object Data { get; set; }
}
```

### ✅ Task 2.2: Add Standard MCP Error Codes
Add error codes per MCP specification [mcp server specifications.md].

Create an enum or constants in `RpcErrorCodes.cs`:
```csharp
public static class RpcErrorCodes
{
    public const int ParseError = -32700;
    public const int InvalidRequest = -32600;
    public const int MethodNotFound = -32601;
    public const int InvalidParams = -32602;
    public const int InternalError = -32603;

    public const int ToolNotFound = -32000;
    public const int ToolExecutionError = -32001;
    public const int ResourceNotFound = -32002;
    public const int ResourceAccessDenied = -32003;
    public const int PromptNotFound = -32004;
    public const int RateLimited = -32005;
}
```

---

## 🌐 Phase 3: Build JSON-RPC Controller and Dispatcher

### ✅ Task 3.1: Create `JsonRpcController.cs`

```csharp
[ApiController]
[Route("api/[controller]")]
public class JsonRpcController : ControllerBase
{
    private readonly RpcDispatcher _dispatcher;

    public JsonRpcController(RpcDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] RpcRequest request)
    {
        var response = await _dispatcher.DispatchAsync(request);
        return Ok(response);
    }
}
```

### ✅ Task 3.2: Implement `RpcDispatcher.cs`

- Parse method (e.g. `"namespace/command"`)
- Use Reflection or Dictionary to route to available services
- Return -32601 error on failure

```csharp
namespace McpServerStarter.Services;

public class RpcDispatcher
{
    private readonly IServiceProvider _services;

    public RpcDispatcher(IServiceProvider services)
    {
        _services = services;
    }

    public async Task<RpcResponse> DispatchAsync(RpcRequest request)
    {
        var response = new RpcResponse { Jsonrpc = "2.0", Id = request.Id };

        if (string.IsNullOrWhiteSpace(request.Method) || !request.Method.Contains("/"))
        {
            response.Error = new RpcError { Code = RpcErrorCodes.InvalidRequest, Message = "Invalid method format: expected 'namespace/operation'" };
            return response;
        }

        var parts = request.Method.Split('/');
        var ns = parts[0];
        var op = parts[1];

        try
        {
            switch (ns.ToLower())
            {
                case "test":
                    var testService = (MCPTestService)_services.GetService(typeof(MCPTestService));
                    response.Result = await testService.EchoAsync(op, request.Params);
                    return response;
                default:
                    response.Error = new RpcError { Code = RpcErrorCodes.MethodNotFound, Message = $"Unknown namespace: {ns}" };
                    return response;
            }
        }
        catch (Exception ex)
        {
            response.Error = new RpcError { Code = RpcErrorCodes.InternalError, Message = "Unhandled exception", Data = ex.Message };
            return response;
        }
    }
}
```

---

## 🧪 Phase 4: Add Test Method for Validation

### ✅ Task 4.1: Create `MCPTestService.cs` in `Services/`

```csharp
public class MCPTestService
{
    public Task<object> EchoAsync(string operation, JObject parameters)
    {
        if (operation != "echo")
        {
            return Task.FromResult<object>(new RpcError { Code = RpcErrorCodes.MethodNotFound, Message = "Unknown command in test namespace." });
        }

        var msg = parameters?["message"]?.ToString() ?? "(empty)";
        return Task.FromResult<object>(new { message = $"Received: {msg}" });
    }
}
```

### ✅ Task 4.2: Register Services in `Program.cs`

```csharp
builder.Services.AddSingleton<RpcDispatcher>();
builder.Services.AddSingleton<MCPTestService>();
```

---

## 🧹 Phase 5: Stubs for Core MCP Namespaces

- Create empty method handlers in files under `/MCPNamespaces/`
- Return predefined errors like -32000 (ToolNotFound) or NotImplemented based on method

| Namespace      | Stub Methods                  |
|----------------|-------------------------------|
| tools/         | list, call                    |
| prompts/       | list, get                     |
| resources/     | list, read                    |
| initialize/    | initialize                    |
| sampling/      | createMessage                 |
| notifications/ | tools/list_changed            |

Example stub:
```csharp
public Task<object> ListAsync(JObject parameters)
{
    return Task.FromException<object>(
      new RpcErrorException(RpcErrorCodes.ToolNotFound, "No tools found."));
}
```

---

## 🧪 Phase 6: Test Coverage & Verification

### ✅ Task 6.1: Add Unit Tests
- `test/echo` returns correct response
- Invalid JSON returns -32700
- Missing method field returns -32600
- Unknown namespace returns -32601

### ✅ Task 6.2: Add Testing Instructions
Provide example request:
```json
POST /api/jsonrpc
{
  "jsonrpc": "2.0",
  "id": "1",
  "method": "test/echo",
  "params": {
    "message": "ping"
  }
}
```

---

## 🚀 Optional Enhancements (Future Tasks)

▪ [ ] Add Swagger UI  
▪ [ ] Add WebSocket transport alternative  
▪ [ ] Add CLI scaffolding for new namespace/tool  
▪ [ ] NuGet packaging for reuse  

---