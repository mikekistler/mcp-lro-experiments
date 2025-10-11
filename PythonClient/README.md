# Python MCP Client

This is a Python MCP client application that demonstrates asynchronous tool calling with the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` 5 times asynchronously (without blocking)
4. Calls `get_random_string` once and waits for the result
5. Reads and displays the results from the 5 `get_random_number` calls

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

## How it works

This application demonstrates the same functionality as the C# and TypeScript clients but using the official Python MCP SDK. It shows how to:

- Set up a stdio transport to communicate with an MCP server
- Initialize an MCP client session with proper configuration
- List available tools from the server
- Make multiple non-blocking (concurrent) tool calls using asyncio tasks
- Make a blocking tool call while other calls are in flight
- Retrieve results from all the calls

The key feature is using Python's `asyncio` to create tasks that can run concurrently, similar to C#'s `ValueTask` or TypeScript's `Promise`. We initiate multiple tool calls, do other work, and then await their results later.

## Project Structure

- `client.py` - Main client application
- `requirements.txt` - Python package dependencies
- `README.md` - This file
