"""
Python MCP Client

This client demonstrates asynchronous tool calling with the Model Context Protocol.
It connects to the StdioServer and makes concurrent tool calls.
"""

import asyncio
from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client


async def main():
    """Main function that runs the MCP client."""

    # Create server parameters for stdio transport
    server_params = StdioServerParameters(
        command="dotnet",
        args=["run", "--project", "../StdioServer"],
        env=None
    )

    # Connect to the server
    async with stdio_client(server_params) as (read, write):
        async with ClientSession(read, write) as session:
            # Initialize the session
            await session.initialize()

            # List available tools
            tools_response = await session.list_tools()
            print("Connected to server with tools:")
            for tool in tools_response.tools:
                print(f"  - {tool.name}")

            # Call the get_random_number tool 5 times without blocking
            print("\nCalling get_random_number tool 5 times without blocking...")

            call_tasks = []
            for i in range(5):
                task = session.call_tool("get_random_number", arguments={})
                call_tasks.append(task)

            # Call get_random_string once and block until it completes
            print("\nCalling get_random_string tool once and blocking until it completes...")
            string_result = await session.call_tool("get_random_string", arguments={})

            print("Result of get_random_string:")
            for block in string_result.content:
                if hasattr(block, 'text'):
                    print(f"  {block.text}")
                else:
                    print(f"  Received unexpected result content of type {type(block).__name__}")

            # Read the results of the get_random_number calls
            print("\nReading results of get_random_number calls in reverse order...")
            for i, task in enumerate(reversed(call_tasks), start=1):
                number_result = await task
                print(f"Result of get_random_number call {i}:")
                for block in number_result.content:
                    if hasattr(block, 'text'):
                        print(f"  {block.text}")
                    else:
                        print(f"  Received unexpected result content of type {type(block).__name__}")


if __name__ == "__main__":
    try:
        asyncio.run(main())
    except KeyboardInterrupt:
        print("\nShutting down...")
    except Exception as error:
        print(f"Error: {error}")
        import sys
        sys.exit(1)
