import { Client } from "@modelcontextprotocol/sdk/client/index.js";
import { StdioClientTransport } from "@modelcontextprotocol/sdk/client/stdio.js";
import { TextContent } from "@modelcontextprotocol/sdk/types";

async function main() {
  // Create a stdio transport to connect to the StdioServer
  const transport = new StdioClientTransport({
    command: "dotnet",
    args: ["run", "--project", "../StdioServer"],
    env: process.env,
    stderr: "inherit",
  });

  // Create the MCP client
  const client = new Client(
    {
      name: "TypeScriptClient",
      version: "1.0.0",
    },
    {
      capabilities: {},
    }
  );

  // Connect to the server
  await client.connect(transport);

  try {
    // List available tools
    const toolsResponse = await client.listTools();
    console.log("Connected to server with tools:");
    for (const tool of toolsResponse.tools) {
      console.log(`  - ${tool.name}`);
    }

    // Call the get_random_number tool and print the result and duration of the call
    console.log("\nCalling get_random_number");

    const startTime = Date.now();
    const numberResult = await client.callTool(
      {
        name: "get_random_number",
        arguments: {},
      },
      undefined, // resultSchema parameter
      {
        timeout: (Number(process.env.DELAY) + 1) * 60 * 1000,
      }
    );
    const duration = (Date.now() - startTime) / 1000;

    console.log("Result of get_random_number call:");
    if (Array.isArray(numberResult.content)) {
      for (const block of numberResult.content as Array<TextContent>) {
        if (block.type === "text") {
          console.log(`  ${block.text}`);
        }
      }
    }

    console.log(`get_random_number call completed in ${duration} s`);
  } finally {
    // Close the connection
    await client.close();
  }
}

// Run the main function
main().catch((error) => {
  console.error("Error:", error);
  process.exit(1);
});
