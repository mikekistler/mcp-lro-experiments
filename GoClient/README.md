# Go MCP Client

This is a Go MCP client application that demonstrates asynchronous tool calling with the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` 5 times asynchronously (without blocking) using goroutines
4. Calls `get_random_string` once and waits for the result
5. Reads and displays the results from the 5 `get_random_number` calls

## Prerequisites

- Go 1.21 or higher
- The StdioServer must be available in `../StdioServer`

## Installation

Initialize the Go module and download dependencies:

```bash
go mod download
```

## Building

```bash
go build -o goclient
```

## Running

```bash
go run main.go
```

Or if you've built the binary:

```bash
./goclient
```

## How it works

This application demonstrates the same functionality as the C#, TypeScript, and Python clients but using the official Go MCP SDK. It shows how to:

- Set up a stdio transport to communicate with an MCP server
- Initialize an MCP client with proper client info
- List available tools from the server
- Make multiple non-blocking (concurrent) tool calls using goroutines
- Make a blocking tool call while other calls are in flight
- Retrieve results from all the calls using channels and sync primitives

The key feature is using Go's goroutines and channels to achieve concurrent execution, similar to C#'s `ValueTask`, TypeScript's `Promise`, or Python's `asyncio` tasks. We start 5 goroutines that make concurrent tool calls, do other work (call get_random_string), and then collect the results from the goroutines.

## Project Structure

- `main.go` - Main client application
- `go.mod` - Go module definition and dependencies
- `README.md` - This file

## Go Concurrency Patterns

This client demonstrates several Go concurrency patterns:
- **Goroutines**: Lightweight threads for concurrent execution
- **Channels**: For communication between goroutines
- **WaitGroups**: For synchronizing goroutine completion
- **Context**: For cancellation and timeout management
