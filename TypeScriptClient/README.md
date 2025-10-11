# TypeScript MCP Client

This is a TypeScript MCP client application that demonstrates asynchronous tool calling with the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` 5 times asynchronously (without blocking)
4. Calls `get_random_string` once and waits for the result
5. Reads and displays the results from the 5 `get_random_number` calls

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

Or for development with auto-reload:

```bash
npm run dev
```

## How it works

This application demonstrates the same functionality as the C# client but using the official TypeScript MCP SDK. It shows how to:

- Set up a stdio transport to communicate with an MCP server
- Initialize an MCP client with proper client info
- List available tools from the server
- Make multiple non-blocking (concurrent) tool calls
- Make a blocking tool call while other calls are in flight
- Retrieve results from all the calls

The key difference from the C# version is that TypeScript uses Promises instead of ValueTasks, but the concept is the same: we can initiate multiple tool calls, do other work, and then await their results later.
