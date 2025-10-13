# Python MCP Client

This is a Python MCP client application that demonstrates tool calling with timing measurement using the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` once and measures the execution time
4. Displays the result and the duration of the call

## Prerequisites

- Python 3.10 or higher
- The StdioServer must be available in `../StdioServer`

## Installation

### Using pip

```bash
pip install -r requirements.txt
```

### Using uv (recommended)

```bash
uv pip install -r requirements.txt
```

Or to create and activate a virtual environment:

```bash
uv venv
source .venv/bin/activate  # On Windows: .venv\Scripts\activate
uv pip install -r requirements.txt
```

## Running

```bash
python client.py
```

Or if you're using a virtual environment:

```bash
source .venv/bin/activate  # On Windows: .venv\Scripts\activate
python client.py
```

To test with a delayed response (useful for testing long-running operations), set the `DELAY` environment variable (in minutes):

```bash
DELAY=1 python client.py
```

This will cause the server to delay its response by the specified number of minutes.

## How it works

This application demonstrates the same functionality as the TypeScript client but using the official Python MCP SDK. It shows how to:

- Set up a stdio transport to communicate with an MCP server
- Pass environment variables to the server process
- Initialize an MCP client session with proper configuration
- List available tools from the server
- Call a tool and measure its execution time
- Handle arbitrarily long tool calls with appropriate timeouts

The client uses `asyncio.wait_for()` with a timeout calculated from the `DELAY` environment variable (plus a 1-minute buffer) to support long-running operations. The timing is measured using Python's `time.time()` to show exactly how long the tool call takes to complete.

## Project Structure

- `client.py` - Main client application
- `requirements.txt` - Python package dependencies
- `README.md` - This file

## Results

## StdioServer

| DELAY (m) | Result |
|------------|--------|
| 1         | Success   |
| 2          | Success   |
| 5          | Success   |
| 10         | Success   |
| 20         | Success (but took longer than expected)   |
| 30         | Success (but took longer than expected)   |

Example log output for 20 minute delay:

```text
(.venv) vscode ➜ .../PythonClient (test-long-running-tool-calls) $ DELAY=20 python client.py

Connected to server with tools:
  - get_random_number
  - get_random_string

Calling get_random_number
info: ModelContextProtocol.Server.McpServer[570385771]
      Server (StdioServer 1.0.0.0), Client (mcp 0.1.0) method 'tools/call' request handler called.
info: ModelContextProtocol.Server.McpServer[1867955179]
      Server (StdioServer 1.0.0.0), Client (mcp 0.1.0) method 'tools/call' request handler completed.
Result of get_random_number call:
  4
get_random_number call completed in 1974.0 s
```

Why 1974 seconds and not 1200 (20 minutes)?

Example log output for 30 minute delay:

```text
$ DELAY=30 python client.py

Calling get_random_number
info: ModelContextProtocol.Server.McpServer[570385771]
      Server (StdioServer 1.0.0.0), Client (mcp 0.1.0) method 'tools/call' request handler called.
info: ModelContextProtocol.Server.McpServer[1867955179]
      Server (StdioServer 1.0.0.0), Client (mcp 0.1.0) method 'tools/call' request handler completed.
Result of get_random_number call:
  77
get_random_number call completed in 2671.0 s
```
