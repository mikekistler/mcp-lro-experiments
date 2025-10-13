# Java MCP Client

This is a Java MCP client application that demonstrates long-running tool calls with the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` once and measures the duration of the call
4. Displays the result and the time taken to complete the call

The client is designed to handle arbitrarily long tool calls by:
- Using a configurable request timeout based on the `DELAY` environment variable (in minutes)
- Setting the timeout to `(DELAY + 1) * 60` seconds to ensure the tool call completes

## Prerequisites

- Java 17 or higher
- Maven 3.6 or higher
- The StdioServer must be available in `../StdioServer`

## Installation

Download dependencies:

```bash
mvn clean install
```

## Building

```bash
mvn compile
```

## Running

By default, the client uses a 2-minute timeout (1-minute delay + 1-minute buffer):

```bash
mvn exec:java
```

To test with a longer delay, set the `DELAY` environment variable (in minutes):

```bash
DELAY=30 mvn exec:java
```

Or build and run the JAR:

```bash
mvn package
DELAY=30 java -jar target/javaclient-1.0.0.jar
```

## How it works

This application demonstrates how to:

- Set up a stdio transport to communicate with an MCP server
- Initialize an MCP client with proper client info
- List available tools from the server
- Make a tool call and measure its duration
- Handle long-running tool calls with appropriate timeouts using the `requestTimeout` configuration

The timeout is calculated as `(DELAY + 1) * 60` seconds, where `DELAY` is read from the environment variable (defaulting to 1 minute if not set). This ensures that even very long-running tool calls will complete successfully.

## Project Structure

- `src/main/java/com/example/javaclient/JavaClient.java` - Main client application
- `pom.xml` - Maven project configuration and dependencies
- `README.md` - This file

## Java Timeout Pattern

This client demonstrates Java's timeout configuration for MCP clients:
- **Duration**: Using `java.time.Duration` for timeout configuration
- **Request Timeout**: Configured on the client builder to apply to all requests
- **Environment Variables**: Reading configuration from environment variables for flexibility

## Results

## StdioServer

| DELAY (m) | Result |
|------------|--------|
| 1          | Success |
| 2          | Success |
| 5          | Success |
| 10         | Success |
| 20         | Success |
| 30         | Success |

Example log output for 20 minute delay:

```text
$ DELAY=20 mvn exec:java
WARNING: A terminally deprecated method in sun.misc.Unsafe has been called
WARNING: sun.misc.Unsafe::staticFieldBase has been called by com.google.inject.internal.aop.HiddenClassDefiner (file:/usr/local/sdkman/candidates/maven/current/lib/guice-5.1.0-classes.jar)
WARNING: Please consider reporting this to the maintainers of class com.google.inject.internal.aop.HiddenClassDefiner
WARNING: sun.misc.Unsafe::staticFieldBase will be removed in a future release
[INFO] Scanning for projects...
[INFO]
[INFO] -----------------------< com.example:javaclient >-----------------------
[INFO] Building Java MCP Client 1.0.0
[INFO]   from pom.xml
[INFO] --------------------------------[ jar ]---------------------------------
[INFO]
[INFO] --- exec:3.5.0:java (default-cli) @ javaclient ---
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.StdioServerTransport[857250842]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (stream) (StdioServer) transport reading messages.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: Microsoft.Hosting.Lifetime[0]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Application started. Press Ctrl+C to shut down.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: Microsoft.Hosting.Lifetime[0]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Hosting environment: Production
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: Microsoft.Hosting.Lifetime[0]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Content root path: /workspaces/mcp-lro-experiments/JavaClient
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[570385771]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0) method 'initialize' request handler called.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[1867955179]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'initialize' request handler completed.
[pool-1-thread-1] INFO io.modelcontextprotocol.client.McpAsyncClient - Server response with Protocol: 2024-11-05, Capabilities: ServerCapabilities[experimental=null, logging=LoggingCapabilities[], prompts=null, resources=null, tools=ToolCapabilities[listChanged=true]], Info: Implementation[name=StdioServer, version=1.0.0.0] and Instructions null
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[570385771]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/list' request handler called.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[1867955179]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/list' request handler completed.
Connected to server with tools:
  - get_random_number
  - get_random_string

Calling get_random_number
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[570385771]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/call' request handler called.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[1867955179]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/call' request handler completed.
Result of get_random_number call:
  21
get_random_number call completed in 1200.1 s
[ForkJoinPool.commonPool-worker-11] WARN io.modelcontextprotocol.client.transport.StdioClientTransport - Process terminated with code 143
[ForkJoinPool.commonPool-worker-10] WARN io.modelcontextprotocol.client.transport.StdioClientTransport - Process terminated with code 143
[INFO] ------------------------------------------------------------------------
[INFO] BUILD SUCCESS
[INFO] ------------------------------------------------------------------------
[INFO] Total time:  20:02 min
[INFO] Finished at: 2025-10-13T20:35:36Z
[INFO] ------------------------------------------------------------------------
```

Example log output for 30 minute delay:

```text
$ DELAY=30 mvn exec:java
WARNING: A terminally deprecated method in sun.misc.Unsafe has been called
WARNING: sun.misc.Unsafe::staticFieldBase has been called by com.google.inject.internal.aop.HiddenClassDefiner (file:/usr/local/sdkman/candidates/maven/current/lib/guice-5.1.0-classes.jar)
WARNING: Please consider reporting this to the maintainers of class com.google.inject.internal.aop.HiddenClassDefiner
WARNING: sun.misc.Unsafe::staticFieldBase will be removed in a future release
[INFO] Scanning for projects...
[INFO]
[INFO] -----------------------< com.example:javaclient >-----------------------
[INFO] Building Java MCP Client 1.0.0
[INFO]   from pom.xml
[INFO] --------------------------------[ jar ]---------------------------------
[INFO]
[INFO] --- exec:3.5.0:java (default-cli) @ javaclient ---
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.StdioServerTransport[857250842]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (stream) (StdioServer) transport reading messages.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: Microsoft.Hosting.Lifetime[0]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Application started. Press Ctrl+C to shut down.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: Microsoft.Hosting.Lifetime[0]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Hosting environment: Production
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: Microsoft.Hosting.Lifetime[0]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Content root path: /workspaces/mcp-lro-experiments/JavaClient
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[570385771]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0) method 'initialize' request handler called.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[1867955179]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'initialize' request handler completed.
[pool-1-thread-1] INFO io.modelcontextprotocol.client.McpAsyncClient - Server response with Protocol: 2024-11-05, Capabilities: ServerCapabilities[experimental=null, logging=LoggingCapabilities[], prompts=null, resources=null, tools=ToolCapabilities[listChanged=true]], Info: Implementation[name=StdioServer, version=1.0.0.0] and Instructions null
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[570385771]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/list' request handler called.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[1867955179]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/list' request handler completed.
Connected to server with tools:
  - get_random_number
  - get_random_string

Calling get_random_number
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[570385771]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/call' request handler called.
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received: info: ModelContextProtocol.Server.McpServer[1867955179]
[pool-4-thread-1] INFO io.modelcontextprotocol.client.transport.StdioClientTransport - STDERR Message received:       Server (StdioServer 1.0.0.0), Client (JavaClient 1.0.0) method 'tools/call' request handler completed.
Result of get_random_number call:
  10
get_random_number call completed in 1800.1 s
[ForkJoinPool.commonPool-worker-10] WARN io.modelcontextprotocol.client.transport.StdioClientTransport - Process terminated with code 143
[ForkJoinPool.commonPool-worker-11] WARN io.modelcontextprotocol.client.transport.StdioClientTransport - Process terminated with code 143
[INFO] ------------------------------------------------------------------------
[INFO] BUILD SUCCESS
[INFO] ------------------------------------------------------------------------
[INFO] Total time:  30:02 min
[INFO] Finished at: 2025-10-13T21:14:36Z
[INFO] ------------------------------------------------------------------------
```
