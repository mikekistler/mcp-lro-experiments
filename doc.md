# A plan for long-running tool calls

There have been many efforts to design a pattern for long-running tool calls for MCP.
The most recent of these is [SEP 1391: Long-Running Operations]

[SEP 1391: Long-Running Operations]: https://github.com/modelcontextprotocol/modelcontextprotocol/issues/1391

While this SEP has much to commend it (I said so in the very first comment on the issue), I think
there is a simpler approach that delivers support for long-running tool calls without new protocol level messages or complexity.

## What is the problem?

I think we should start by being clear about the problem we are trying to solve.

First let me present the results of some experiments I did with long-running tool calls in MCP.

### Long-running tool calls with the stdio transport

I wrote a simple tool that simulates a long-running operation by sleeping for an arbitrary number of minutes before returning a result.
Then, with the help of Claude/Copilot, I wrote clients in C#, Python, Typescript, Go, and Java to call this tool using the stdio transport.
I could vary the duration of the tool call with an environment variable.

Then I ran the clients with different durations of tool call. For all tool call durations from 1 minute to 30 minutes, all these clients were able to wait for the tool to complete and return a successful result.

This shows that the stdio transport, and the official MCP client libraries for C#, Python, Typescript, Go, and Java, are capable of supporting long-running tool calls.

### Concurrent tool calls

There is some confusion about whether MCP supports concurrent tool calls. For example, SEP 1391 says:

> The current MCP specification only supports single request-response tool execution

This is not correct. MCP does support concurrent tool calls. To validate this, I wrote (with the help of Claude/Copilot) MCP apps in C#, Python, Typescript, Go, and Java, using the official MCP client libraries, that make multiple concurrent tool calls using the stdio transport.
Specifically, the apps:

- Start 5 tool calls concurrently, without waiting for any of them to complete.
- Issue a tool call for a different tool, and wait for it to complete.
- Wait for all the original 5 tool calls to complete, in reverse order.

All these apps worked correctly, demonstrating that MCP does support concurrent tool calls.

### What about the Streamable HTTP transport?

The current design of the Streamable HTTP transport requires that the tool call result is sent as a response to the HTTP request that initiated the tool call.
This means that the HTTP connection must be kept open until the tool call completes.

This _is_ a problem because most standard HTTP clients, servers, and intermediaries (e.g. proxies, load balancers, etc.) have timeouts that will close connections that are idle for too long.

It is because of these timeouts that the Streamable HTTP transport cannot currently support long-running tool calls.

### A clear and concise summary of the problem

Based on this information, I believe that:

1. The stdio transport and the official MCP client libraries for C#, Python, Typescript, Go, and Java are capable of supporting long-running tool calls.
1. By extension, the MCP protocol itself is capable of supporting long-running tool calls.
1. MCP does support concurrent tool calls, contrary to the claim made in SEP 1391.
1. The only problem with long-running tool calls is that the current design of the Streamable HTTP transport cannot support them because of timeouts in standard HTTP clients, servers, and intermediaries.

## The simple solution

For the Streamable HTTP transport, this problem can be solved using standard HTTP mechanisms: namely a 202 response with a Location Header containing a URL to a status monitor for the tool call.
This is a well-known pattern for handling long-running operations in HTTP APIs.

When the client receives a 202 response with a Location response header, it can poll the status endpoint until the tool call is complete.

The status endpoint returns 202 Accepted while the tool call is still in progress, and then returns a 200 OK response with the final result of the tool call once it is complete. The server retains the result of the tool call for a configurable period to allow the client to retrieve it.

This completely solves the open connection problem within the Streamable HTTP transport layer. It does not require new protocol-level features.

For Hosts/Clients that need to adjust behavior for long running tools (e.g. disabling time outs), a simple tool annotation is all that is needed. We already have tool annotations for idempotency and other tool behaviors. An annotation is the logical place to put this information.

## Comparison with SEP 1391

In comparison with SEP 1391, this approach has several advantages. It:

- Requires no new protocol messages
- Avoids complexity for MCP hosts by embedding the necessary feature into the client / transport.

## Backwards compatibility

This approach is fully backwards compatible. Existing MCP clients and hosts that use the Streamable HTTP transport will continue to work as before. Support for long-running tool calls would be enabled transparently for clients / servers using a new protocol version.

## Reference Implementation

I have a working prototype of the server side of this design in the C# SDK.

https://github.com/mikekistler/csharp-sdk/tree/simple-lros

The implementation is less than 200 lines of code, including comments.
