# Development Plan
---

## ✅ Overview: MCP Server (.NET Starter Template)

🧩 **Goal**: Build a .NET-ready MCP server scaffold with:
- JSON-RPC 2.0 support
- All MCP standard error codes
- Namespace-based method routing
- Test endpoint to validate configuration
- Extensible structure for adding tools/resources/prompts/etc.

---

## 📦 Recommended Tech Stack

| Component        | Technology                  |
|------------------|------------------------------|
| Runtime          | .NET 6.0 or 7.0              |
| Web API layer    | ASP.NET Core Web API         |
| JSON-RPC support | Custom middleware / library  |
| Transport layer  | HTTP + optional WebSockets   |
| Event streaming  | Server-Sent Events (SSE - future-ready) |
| Package manager  | NuGet                        |

---

## 🧱 Project Structure

```
McpServerStarter/
│
├── Controllers/
│   └── JsonRpcController.cs       <-- Routes all JSON-RPC requests
│
├── Services/
│   └── RpcDispatcher.cs           <-- Routes to MCP methods by namespace/operation
│   └── MCPTestService.cs          <-- Simple test method
│
├── Models/
│   └── RpcRequest.cs
│   └── RpcResponse.cs
│   └── RpcError.cs                <-- Includes all -32xxx codes
│
├── MCPNamespaces/
│   └── ToolsNamespace.cs
│   └── InitializeNamespace.cs
│   └── ... (Resources, Prompts, etc.)
│
└── Program.cs / Startup.cs
```

---

## 🛠️ Features to Implement

### 1. JSON-RPC 2.0 Request Handling
- Parse incoming requests
- Validate structure
- Dispatch based on `"method": "namespace/operation"`

### 2. Error Handling
Use MCP standard error codes per spec:

| Error Code | Name | Reason |
|------------|------|--------|
| -32700 | Parse Error | Invalid JSON |
| -32600 | Invalid Request | Missing fields |
| -32601 | Method Not Found | Routing failed |
| -32000 to -32005 | MCP-specific errors | Tool errors, access, rate limits, etc. [mcp server specifications.md] |

### 3. Core Namespaces Skeletons
Implement base routing logic for:

- initialize/initialize
- tools/list
- tools/call
- resources/list/read
- prompts/list/get
- sampling/createMessage
- notifications/tools/list_changed

(Just return stub responses for now.)

### 4. Test Functionality
Create a test namespace method, e.g.:
```json
method: "test/echo"
params: { "message": "ping" }
result: { "message": "Received ping" }
```

Also provide a CLI or Postman collection for quick testing.

---

## ✅ MVP Acceptance Criteria

- [ ] `/api/jsonrpc` POST endpoint accepts valid JSON-RPC 2.0 requests
- [ ] Known method name `test/echo` returns proper result
- [ ] Known namespace stubs return `NotImplemented` with -32601 or -32001 errors where appropriate
- [ ] Errors for malformed JSON or unknown methods work as per the spec [mcp server specifications.md]
- [ ] Codebase organized for easy namespace/tool extension

---