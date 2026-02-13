# mcp-lro-experiments

Experiments with long running tool calls in MCP

## StdioServer

| Delay (s) | Result |
|------------|--------|
| 2          | Success     |
| 20         | Success - Displayed "Working" after about 15 seconds    |
| 60         | Success   |
| 90         | Success   |
| 120        | Success   |
| 180        | Success   |
| 240        | Success   |
| 300        | Success   |
| 360        | Success   |
| 480        | Success   |
| 600        | Success   |
| 960        | Success   |
| 1560       | Success   |
| 1800       | Success   |

Example log output for 120 second delay:

```text
2025-10-02 06:54:41.823 [warning] [server stderr]       Server (StdioServer 1.0.0.0), Client (Visual Studio Code 1.104.2) method 'tools/call' request handler called.
2025-10-02 06:56:41.845 [warning] [server stderr] info: ModelContextProtocol.Server.McpServer[1867955179]
2025-10-02 06:56:41.848 [warning] [server stderr]       Server (StdioServer 1.0.0.0), Client (Visual Studio Code 1.104.2) method 'tools/call' request handler completed.
```

10 minute delay:

```text
2025-10-02 08:00:17.357 [warning] [server stderr]       Server (StdioServer 1.0.0.0), Client (Visual Studio Code 1.104.2) method 'tools/call' request handler called.
2025-10-02 08:10:17.380 [warning] [server stderr] info: ModelContextProtocol.Server.McpServer[1867955179]
2025-10-02 08:10:17.381 [warning] [server stderr]       Server (StdioServer 1.0.0.0), Client (Visual Studio Code 1.104.2) method 'tools/call' request handler completed.
```

30 minute delay:

```text
2025-10-02 09:43:29.521 [warning] [server stderr]       Server (StdioServer 1.0.0.0), Client (Visual Studio Code 1.104.2) method 'tools/call' request handler called.
2025-10-02 10:13:29.586 [warning] [server stderr] info: ModelContextProtocol.Server.McpServer[1867955179]
2025-10-02 10:13:29.586 [warning] [server stderr]       Server (StdioServer 1.0.0.0), Client (Visual Studio Code 1.104.2) method 'tools/call' request handler completed.
```

## HTTPServer

| Delay (s)  | Result    |
|------------|-----------|
| 10         | Success   |
| 30         | Success   |
| 60         | Success   |
| 90         | Success   |
| 120        | Success   |
| 180        | Success   |
| 240        | Success   |
| 300        | Success   |
| 360        | Success   |
| 480        | Success   |
| 600        | Success   |
| 900        | Success   |
| 1200       | Success   |
| 1500       | Success   |
| 1800       | Success   |

If the EventStreamStore is disabled, LRO tool calls fail with this error:
> The request was canceled due to the configured HttpClient.Timeout of 100 seconds elapsing.

More things to explore:

- How can the server disconnect a client while an LRO is in progress?
- Can the server selectively buffer events -- e.g. discard progress events but keep completion events?
- What are best practices for the server to avoid resource exhaustion with many concurrent LROs?
- How to handle reconnecting to servers behind load balancers?
- Can the server influence the "retry-after" time for polling?
