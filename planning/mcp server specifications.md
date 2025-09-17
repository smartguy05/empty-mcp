# Model Context Protocol (MCP) Server Endpoints and Message Formats

The **Model Context Protocol (MCP)** is a standardized communication framework that allows AI models to interact with external tools and data sources through a client-server architecture. All MCP communication follows the **JSON-RPC 2.0 specification**.

## Core Architecture

MCP operates on a **client-server architecture** where:

- **Host**: The AI-enabled application or runtime (like Claude Desktop, Cursor, or an IDE)
- **Client**: Resides within the host and handles MCP protocol communication
- **Server**: Lightweight programs that expose specific capabilities (tools, resources, prompts) to clients

## Message Format Foundation

All MCP messages use **JSON-RPC 2.0** format with three fundamental message types:

### Request Format
```json
{
  "jsonrpc": "2.0",
  "id": "unique-request-identifier",
  "method": "namespace/operation",
  "params": {
    // Method-specific parameters
  }
}
```

### Response Format
```json
{
  "jsonrpc": "2.0",
  "id": "unique-request-identifier",
  "result": {
    // Method-specific result data
  }
}
```

### Error Format
```json
{
  "jsonrpc": "2.0",
  "id": "unique-request-identifier",
  "error": {
    "code": -32602,
    "message": "Invalid params",
    "data": {
      // Additional error information
    }
  }
}
```

### Notification Format
```json
{
  "jsonrpc": "2.0",
  "method": "namespace/notification",
  "params": {
    // Notification parameters
  }
}
```

## Core MCP Endpoints

### Lifecycle Management

#### Initialize Request
Establishes connection and negotiates capabilities:
```json
{
  "method": "initialize",
  "params": {
    "protocolVersion": "1.0.0",
    "capabilities": {
      "tools": true,
      "resources": {
        "subscribe": true,
        "listChanged": true
      },
      "prompts": {
        "listChanged": true
      },
      "experimental": {
        "sampling": true
      }
    },
    "clientInfo": {
      "name": "My AI Assistant",
      "version": "2.1.0"
    }
  }
}
```

#### Initialize Response
```json
{
  "result": {
    "protocolVersion": "1.0.0",
    "capabilities": {
      "tools": {
        "listChanged": true
      },
      "resources": {
        "subscribe": true,
        "listChanged": true
      },
      "experimental": {}
    },
    "serverInfo": {
      "name": "Database MCP Server",
      "version": "1.5.2"
    }
  }
}
```

#### Other Lifecycle Methods
- **`initialized`** (notification): Confirms initialization complete
- **`shutdown`** (request): Initiates graceful shutdown
- **`exit`** (notification): Forces immediate termination

### Tools Endpoints

#### `tools/list` - Discover Available Tools
**Request**:
```json
{
  "method": "tools/list",
  "params": {
    "cursor": "optional-pagination-cursor"
  }
}
```

**Response**:
```json
{
  "result": {
    "tools": [
      {
        "name": "query_database",
        "description": "Execute SQL queries against the database",
        "inputSchema": {
          "type": "object",
          "properties": {
            "query": {
              "type": "string",
              "description": "SQL query to execute",
              "maxLength": 10000
            },
            "database": {
              "type": "string",
              "enum": ["production", "staging", "analytics"],
              "description": "Target database"
            },
            "parameters": {
              "type": "array",
              "items": {
                "type": "string"
              },
              "description": "Query parameters for prepared statements"
            }
          },
          "required": ["query"],
          "additionalProperties": false
        }
      }
    ],
    "nextCursor": "optional-next-page-cursor"
  }
}
```

#### `tools/call` - Execute a Tool
**Request**:
```json
{
  "method": "tools/call",
  "params": {
    "name": "query_database",
    "arguments": {
      "query": "SELECT * FROM users WHERE created_at > ?",
      "database": "production",
      "parameters": ["2024-01-01"]
    }
  }
}
```

**Response**:
```json
{
  "result": {
    "content": [
      {
        "type": "text",
        "text": "Query executed successfully. Found 1,234 users created after 2024-01-01."
      },
      {
        "type": "resource",
        "resource": {
          "uri": "memory://query-results/abc123",
          "name": "Query Results",
          "mimeType": "application/json"
        }
      }
    ],
    "isError": false
  }
}
```

#### `notifications/tools/list_changed` - Tool List Updates
**Notification**:
```json
{
  "method": "notifications/tools/list_changed",
  "params": {}
}
```

### Resources Endpoints

#### `resources/list` - Discover Available Resources
**Request**:
```json
{
  "method": "resources/list",
  "params": {
    "cursor": "optional-pagination-cursor"
  }
}
```

**Response**:
```json
{
  "result": {
    "resources": [
      {
        "uri": "file:///var/log/app.log",
        "name": "Application Log",
        "description": "Real-time application log file",
        "mimeType": "text/plain"
      },
      {
        "uri": "database://users/table",
        "name": "Users Table",
        "description": "User account information",
        "mimeType": "application/json"
      }
    ],
    "nextCursor": "optional-next-page-cursor"
  }
}
```

#### `resources/read` - Access Resource Content
**Request**:
```json
{
  "method": "resources/read",
  "params": {
    "uri": "file:///var/log/app.log"
  }
}
```

**Response**:
```json
{
  "result": {
    "contents": [
      {
        "uri": "file:///var/log/app.log",
        "mimeType": "text/plain",
        "text": "2024-06-24 10:30:15 INFO Application started\n2024-06-24 10:30:16 INFO Database connection established"
      }
    ]
  }
}
```

#### `resources/subscribe` - Subscribe to Resource Changes
**Request**:
```json
{
  "method": "resources/subscribe",
  "params": {
    "uri": "file:///var/log/app.log"
  }
}
```

#### `notifications/resources/updated` - Resource Change Notifications
**Notification**:
```json
{
  "method": "notifications/resources/updated",
  "params": {
    "uri": "file:///var/log/app.log"
  }
}
```

### Prompts Endpoints

#### `prompts/list` - Discover Available Prompts
**Request**:
```json
{
  "method": "prompts/list",
  "params": {
    "cursor": "optional-pagination-cursor"
  }
}
```

**Response**:
```json
{
  "result": {
    "prompts": [
      {
        "name": "analyze_data",
        "description": "Analyze dataset and provide insights",
        "arguments": [
          {
            "name": "dataset",
            "description": "Dataset to analyze",
            "required": true
          },
          {
            "name": "metrics",
            "description": "Specific metrics to focus on",
            "required": false
          }
        ]
      }
    ],
    "nextCursor": "optional-next-page-cursor"
  }
}
```

#### `prompts/get` - Retrieve a Specific Prompt
**Request**:
```json
{
  "method": "prompts/get",
  "params": {
    "name": "analyze_data",
    "arguments": {
      "dataset": "sales_data_2024",
      "metrics": "revenue,growth,churn"
    }
  }
}
```

**Response**:
```json
{
  "result": {
    "description": "Analysis prompt for sales data",
    "messages": [
      {
        "role": "user",
        "content": {
          "type": "text",
          "text": "Please analyze the sales_data_2024 dataset focusing on revenue, growth, and churn metrics. Provide insights and recommendations."
        }
      }
    ]
  }
}
```

#### `notifications/prompts/list_changed` - Prompt List Updates
**Notification**:
```json
{
  "method": "notifications/prompts/list_changed",
  "params": {}
}
```

### Sampling Endpoints

#### `sampling/createMessage` - Request AI Completion
**Request**:
```json
{
  "method": "sampling/createMessage",
  "params": {
    "messages": [
      {
        "role": "user",
        "content": {
          "type": "text",
          "text": "Please analyze this code for potential improvements"
        }
      }
    ],
    "modelPreferences": {
      "hints": [{"name": "claude-3-sonnet"}],
      "costPriority": 0.5,
      "speedPriority": 0.3,
      "intelligencePriority": 0.8
    },
    "systemPrompt": "You are a helpful code reviewer",
    "includeContext": "thisServer",
    "temperature": 0.7,
    "maxTokens": 1000,
    "stopSequences": ["END_ANALYSIS"]
  }
}
```

**Response**:
```json
{
  "result": {
    "model": "claude-3-sonnet",
    "stopReason": "end_turn",
    "role": "assistant",
    "content": {
      "type": "text",
      "text": "Here are some suggestions for improving your code..."
    }
  }
}
```

## Standard Error Codes

MCP defines standard JSON-RPC error codes plus MCP-specific extensions:

| Code | Name | Description |
|------|------|-------------|
| -32700 | Parse Error | Invalid JSON received |
| -32600 | Invalid Request | JSON-RPC format error |
| -32601 | Method Not Found | Method doesn't exist |
| -32602 | Invalid Params | Invalid parameters |
| -32603 | Internal Error | Server internal error |
| -32000 | Tool Not Found | Requested tool doesn't exist |
| -32001 | Tool Execution Error | Tool failed to execute |
| -32002 | Resource Not Found | Requested resource doesn't exist |
| -32003 | Resource Access Denied | Insufficient permissions |
| -32004 | Prompt Not Found | Requested prompt doesn't exist |
| -32005 | Rate Limited | Too many requests |

## Core Namespaces

MCP organizes methods into logical namespaces:

| Namespace | Purpose | Example Methods |
|-----------|---------|-----------------|
| `initialize` | Session setup | `initialize` |
| `tools` | Tool operations | `tools/list`, `tools/call` |
| `resources` | Resource access | `resources/list`, `resources/read` |
| `prompts` | Prompt templates | `prompts/list`, `prompts/get` |
| `sampling` | AI completions | `sampling/createMessage` |
| `notifications` | Event notifications | `notifications/tools/list_changed` |

## Transport Support

MCP supports multiple transport mechanisms:

- **stdio**: Local process communication
- **HTTP/HTTPS**: Network API access with Server-Sent Events (SSE) for server-to-client messages
- **WebSocket**: Real-time bidirectional communication

This comprehensive protocol enables AI applications to dynamically discover and interact with external capabilities while maintaining standardized communication patterns and robust error handling.
