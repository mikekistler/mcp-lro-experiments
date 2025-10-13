# TypeScript MCP Client

This is a TypeScript MCP client application that demonstrates tool calling with timeout configuration using the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` once and measures the duration of the call
4. Configures a custom timeout based on the `DELAY` environment variable

## Prerequisites

- Node.js 18 or higher
- The StdioServer must be available in `../StdioServer`

## Installation

```bash
npm install
```

## Running

```bash
npm start
```

You can set the `DELAY` environment variable to control the server-side delay in seconds:

```bash
DELAY=20 npm start
```

Or for development with auto-reload:

```bash
npm run dev
```

## How it works

This application demonstrates the same functionality as the C# client but using the official TypeScript MCP SDK. It shows how to:

- Set up a stdio transport to communicate with an MCP server
- Initialize an MCP client with proper client info
- List available tools from the server
- Call a tool with a custom timeout configuration
- Measure the duration of a tool call

The application configures the request timeout dynamically based on the `DELAY` environment variable, setting it to `(DELAY + 1) * 60 * 1000` milliseconds. This ensures the timeout is long enough to accommodate the server-side delay.

**Note:** The `callTool` method accepts three parameters:
1. `params` - the request parameters (tool name and arguments)
2. `resultSchema` - optional result schema for validation (pass `undefined` if not needed)
3. `options` - optional RequestOptions including `timeout` in milliseconds

The default timeout is 60 seconds (60000 ms) if not specified.

## Results

## StdioServer

| DELAY (m) | Result |
|------------|--------|
| 2          | Success   |
| 5          | Success   |
| 10         | Success   |
| 20         | Success   |
| 30         | Success   |

Example log output for 20 minute delay:

```text
Calling get_random_number
info: ModelContextProtocol.Server.McpServer[570385771]
      Server (StdioServer 1.0.0.0), Client (TypeScriptClient 1.0.0) method 'tools/call' request handler called.
info: ModelContextProtocol.Server.McpServer[1867955179]
      Server (StdioServer 1.0.0.0), Client (TypeScriptClient 1.0.0) method 'tools/call' request handler completed.
Result of get_random_number call:
  34
get_random_number call completed in 1200.144 s
```

Example log output for 30 minute delay:

```text
Calling get_random_number
info: ModelContextProtocol.Server.McpServer[570385771]
      Server (StdioServer 1.0.0.0), Client (TypeScriptClient 1.0.0) method 'tools/call' request handler called.
info: ModelContextProtocol.Server.McpServer[1867955179]
      Server (StdioServer 1.0.0.0), Client (TypeScriptClient 1.0.0) method 'tools/call' request handler completed.
Result of get_random_number call:
  1
get_random_number call completed in 1800.057 s
```
