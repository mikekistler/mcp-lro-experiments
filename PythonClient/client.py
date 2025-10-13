"""
Python MCP Client

This client demonstrates asynchronous tool calling with the Model Context Protocol.
It connects to the StdioServer and makes a single tool call with timing measurement.
"""

import asyncio
import os
import time
from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client


async def main():
    """Main function that runs the MCP client."""

    # Create server parameters for stdio transport
    server_params = StdioServerParameters(
        command="dotnet",
        args=["run", "--project", "../StdioServer"],
        env=os.environ.copy()  # Make sure to pass the environment variables (for DELAY)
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

            # Call the get_random_number tool and print the result and duration of the call
            print("\nCalling get_random_number")

            start_time = time.time()

            # Get timeout from environment variable DELAY (in minutes) + 1 minute buffer
            delay_minutes = int(os.environ.get("DELAY", "0"))
            timeout_seconds = (delay_minutes + 1) * 60

            try:
                number_result = await asyncio.wait_for(
                    session.call_tool("get_random_number", arguments={}),
                    timeout=timeout_seconds if timeout_seconds > 60 else None
                )
                duration = time.time() - start_time

                print("Result of get_random_number call:")
                for block in number_result.content:
                    if hasattr(block, 'text'):
                        print(f"  {block.text}")
                    else:
                        print(f"  Received unexpected result content of type {type(block).__name__}")

                print(f"get_random_number call completed in {duration:.1f} s")
            except asyncio.TimeoutError:
                print(f"Tool call timed out after {timeout_seconds} seconds")


if __name__ == "__main__":
    try:
        asyncio.run(main())
    except KeyboardInterrupt:
        print("\nShutting down...")
    except Exception as error:
        print(f"Error: {error}")
        import sys
        sys.exit(1)
