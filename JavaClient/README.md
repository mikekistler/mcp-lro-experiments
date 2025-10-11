# Java MCP Client

This is a Java MCP client application that demonstrates asynchronous tool calling with the Model Context Protocol.

## What it does

1. Connects to an MCP server via stdio transport (the StdioServer in the parent directory)
2. Lists available tools from the server
3. Calls `get_random_number` 5 times asynchronously (without blocking) using CompletableFuture
4. Calls `get_random_string` once and waits for the result
5. Reads and displays the results from the 5 `get_random_number` calls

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

Using Maven exec plugin:

```bash
mvn exec:java
```

Or build and run the JAR:

```bash
mvn package
java -jar target/javaclient-1.0.0.jar
```

## How it works

This application demonstrates the same functionality as the C#, TypeScript, Python, and Go clients but using the official Java MCP SDK. It shows how to:

- Set up a stdio transport to communicate with an MCP server
- Initialize an MCP client with proper client info
- List available tools from the server
- Make multiple non-blocking (concurrent) tool calls using CompletableFuture
- Make a blocking tool call while other calls are in flight
- Retrieve results from all the calls

The key feature is using Java's `CompletableFuture` API to achieve concurrent execution, similar to C#'s `ValueTask`, TypeScript's `Promise`, Python's `asyncio` tasks, or Go's goroutines. We create 5 CompletableFutures that make concurrent tool calls, do other work (call get_random_string), and then await their results using `.join()`.

## Project Structure

- `src/main/java/com/example/javaclient/JavaClient.java` - Main client application
- `pom.xml` - Maven project configuration and dependencies
- `README.md` - This file

## Java Async Patterns

This client demonstrates Java's modern async patterns:
- **CompletableFuture**: For asynchronous computations
- **join()**: Blocking wait for future completion
- **Pattern Matching**: Using instanceof with pattern variables (Java 17+)
