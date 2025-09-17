# 📘 **Claude Code Helper Guide: MCP Server Project**  
---

## 🔄 **Project Context to Always Provide Claude**  
**Include these in every new conversation about the project**:
1. **MCP Spec Summary**:  
   ```text
   - JSON-RPC 2.0 standard (exact request/response format in specifications.md)
   - Namespaces: tools/, resources/, prompts/, initialize/, notifications/, sampling/
   - Error codes: -32xxx series for MCP-specific errors (full list in specs)
   ```

2. **Key Project Goals**:  
   ```text
   Create extensible C#/.NET MCP server template with:
   - Strict JSON-RPC 2.0 compliance
   - Namespace-based method routing
   - Pre-configured error handling
   - Validation for new contributors' code
   ```

---

## 🛠️ **Code Structure Reference**  

### 1. Code File Template (for new classes)
```csharp
// FILE: Services/ExampleService.cs
namespace McpServerStarter.Services;

public class ExampleService
{
    // Method naming: [Namespace] + [Operation] + Async
    public async Task<object> HandleExampleAsync(JObject parameters)
    {
        // Validate params first
        if (!parameters.ContainsKey("requiredField"))
        {
            throw new RpcErrorException(RpcErrorCodes.InvalidParams, 
                "Missing requiredField parameter");
        }

        // Your logic here
        
        return new { success = true }; // Response shaping
    }
}
```

### 2. Request Handling Rules  
All methods must:  
- Validate `parameters` using `JObject` inspection  
- Return `Task<object>` with serializable response data  
- Throw `RpcErrorException` (custom exception below) on failure:  
  ```csharp
  public class RpcErrorException : Exception
  {
      public int ErrorCode { get; }
      public RpcErrorException(int code, string message) 
          : base(message) => ErrorCode = code;
  }
  ```

---

## 🔍 **Validation Standards**  

### 1. Parameter Validation Example
```csharp
// Ensure required parameters exist
if (!parameters.TryGetValue("fileName", out JToken? fileNameToken))
{
    throw new RpcErrorException(RpcErrorCodes.InvalidParams, 
        "fileName parameter is required");
}

// Validate parameter type
if (fileNameToken?.Type != JTokenType.String)
{
    throw new RpcErrorException(RpcErrorCodes.InvalidParams, 
        "fileName must be a string");
}

string fileName = fileNameToken.Value<string>();
```

### 2. Namespace Method Structure  
Method routing requires split namespace/operation:  
```text
Method: "resources/read" →  
Namespace: "resources" → ResourcesNamespace.cs  
Operation: "read" → ResourcesNamespace.ReadAsync()
```

---

## 🧪 **Testing Protocol**  

### 1. Required Test Scenarios  
For every new method:  
```json
// Valid Request
{
  "jsonrpc": "2.0",
  "id": "test1",
  "method": "tools/list",
  "params": {}
}

// Invalid Method
{
  "jsonrpc": "2.0",
  "id": "test2",
  "method": "invalid_namespace/ghostMethod",
  "params": {}
}

// Missing Params 
{
  "jsonrpc": "2.0",
  "id": "test3",
  "method": "resources/read",
  "params": {} // Should require 'resourceId'
}
```

---

## 💬 **Optimizing Claude Interactions**  

### Sample Prompt Format:  
```markdown
**Context**:  
- MCP spec attached  
- Current task: Implement tools/list method  

**File**: Services/ToolsService.cs (existing code shown below)  
```csharp
// Existing code here...
```

**Requirements**:  
- Return mock tool list for now  
- Validate API version parameter exists  

**Example Request**:  
```json
{
  "jsonrpc": "2.0",
  "id": "claude-test",
  "method": "tools/list",
  "params": { "apiVersion": 1 }
}
``` 

**Expected Response**:  
```json
{
  "jsonrpc": "2.0",
  "id": "claude-test",
  "result": {
    "tools": [{"name": "test-tool", "description": "Example tool"}]
  }
}
```
```

---

## 🚀 **Quick-Start Checklist for New Features**  
1. Re-provide MCP spec context  
2. State target namespace/method  
3. Share existing code snippets (if any)  
4. Provide sample valid/invalid requests  
5. Specify success/failure criteria  

---
