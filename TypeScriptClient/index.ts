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

    // Call the get_random_number tool 5 times without blocking
    console.log("\nCalling get_random_number tool 5 times without blocking...");

    const callPromises: Promise<any>[] = [];
    for (let i = 0; i < 5; i++) {
      const promise = client.callTool({
        name: "get_random_number",
        arguments: {},
      });
      callPromises.push(promise);
    }

    // Call get_random_string once and block until it completes
    console.log(
      "\nCalling get_random_string tool once and blocking until it completes..."
    );
    const stringResult = await client.callTool({
      name: "get_random_string",
      arguments: {},
    });

    console.log("Result of get_random_string:");
    if (Array.isArray(stringResult.content)) {
      for (const block of stringResult.content as Array<TextContent>) {
        if (block.type === "text") {
          console.log(`  ${block.text}`);
        } else {
          console.log(`  Received unexpected result content of type ${block.type}`);
        }
      }
    } else {
      console.log("  Received unexpected result: content is not an array");
    }

    // Read the results of the get_random_number calls
    console.log("\nReading results of get_random_number calls in reverse order...");
    for (let i = callPromises.length - 1; i >= 0; i--) {
      const numberResult = await callPromises[i];
      console.log(`Result of get_random_number call ${i + 1}:`);
      for (const block of numberResult.content) {
        if (block.type === "text") {
          console.log(`  ${block.text}`);
        } else {
          console.log(`  Received unexpected result content of type ${block.type}`);
        }
      }
    }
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
