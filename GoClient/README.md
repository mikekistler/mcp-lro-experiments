# Go MCP Client

This is a Go MCP client application that demonstrates long-running tool calls with the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` once and measures the duration of the call
4. Displays the result and the time taken to complete the call

The client is designed to handle arbitrarily long tool calls by:
- Using a context with a timeout based on the `DELAY` environment variable (in minutes)
- Setting the timeout to `(DELAY + 1) * 60` seconds to ensure the tool call completes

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

By default, the client uses a 2-minute timeout (1-minute delay + 1-minute buffer):

```bash
go run main.go
```

To test with a longer delay, set the `DELAY` environment variable (in minutes):

```bash
DELAY=30 go run main.go
```

Or if you've built the binary:

```bash
DELAY=30 ./goclient
```

## How it works

This application demonstrates how to:

- Set up a stdio transport to communicate with an MCP server
- Initialize an MCP client with proper client info
- List available tools from the server
- Make a tool call and measure its duration
- Handle long-running tool calls with appropriate timeouts using Go's `context.WithTimeout`

The timeout is calculated as `(DELAY + 1) * 60` seconds, where `DELAY` is read from the environment variable (defaulting to 1 minute if not set). This ensures that even very long-running tool calls will complete successfully.

## Project Structure

- `main.go` - Main client application
- `go.mod` - Go module definition and dependencies
- `README.md` - This file

## Go Context Pattern

This client demonstrates Go's context pattern for managing timeouts:
- **Context with Timeout**: Used to set a deadline for the entire operation
- **Graceful Cancellation**: The context is properly canceled when the operation completes or times out

## Results

## StdioServer

| DELAY (m) | Result |
|------------|--------|
| 1          | Success   |
| 2          | Success   |
| 5          | Success   |
| 10         | Success   |
| 20         | Success   |
| 30         |    |

Example log output for 20 minute delay:

```text
$ DELAY=20 go run main.go
Connected to server with tools:
  - get_random_number
  - get_random_string

Calling get_random_number
Result of get_random_number call:
  46
get_random_number call completed in 1200.1 s
```

Example log output for 30 minute delay:

```text
$ DELAY=30 go run main.go
Connected to server with tools:
  - get_random_number
  - get_random_string

Calling get_random_number
Result of get_random_number call:
  42
get_random_number call completed in 1800.1 s
```

It is a coincidence that the random number is 42!
