package com.example.javaclient;

import io.modelcontextprotocol.client.McpClient;
import io.modelcontextprotocol.client.transport.ServerParameters;
import io.modelcontextprotocol.client.transport.StdioClientTransport;
import io.modelcontextprotocol.spec.McpSchema;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.concurrent.CompletableFuture;

public class JavaClient {

    public static void main(String[] args) {
        try {
            new JavaClient().run();
        } catch (Exception e) {
            System.err.println("Error: " + e.getMessage());
            e.printStackTrace();
            System.exit(1);
        }
    }

    public void run() throws Exception {
        // Create server parameters for stdio transport
        ServerParameters params = ServerParameters.builder("dotnet")
                .args(List.of("run", "--project", "../StdioServer"))
                .build();

        // Create stdio client transport
        var transport = new StdioClientTransport(params);

        // Create client
        var clientSpec = McpClient.sync(transport)
                .clientInfo(new McpSchema.Implementation("JavaClient", "1.0.0"))
                .requestTimeout(java.time.Duration.ofSeconds(30));

        var client = clientSpec.build();

        try {
            // Initialize the client
            client.initialize();

            // List available tools
            var toolsResult = client.listTools();
            System.out.println("Connected to server with tools:");
            for (var tool : toolsResult.tools()) {
                System.out.println("  - " + tool.name());
            }

            // Call the get_random_number tool 5 times without blocking
            System.out.println("\nCalling get_random_number tool 5 times without blocking...");

            List<CompletableFuture<McpSchema.CallToolResult>> callFutures = new ArrayList<>();
            for (int i = 0; i < 5; i++) {
                var request = new McpSchema.CallToolRequest("get_random_number", new HashMap<>());
                CompletableFuture<McpSchema.CallToolResult> future = CompletableFuture.supplyAsync(() -> {
                    try {
                        return client.callTool(request);
                    } catch (Exception e) {
                        throw new RuntimeException(e);
                    }
                });
                callFutures.add(future);
            }

            // Call get_random_string once and block until it completes
            System.out.println("\nCalling get_random_string tool once and blocking until it completes...");
            var stringRequest = new McpSchema.CallToolRequest("get_random_string", new HashMap<>());
            var stringResult = client.callTool(stringRequest);

            System.out.println("Result of get_random_string:");
            for (var content : stringResult.content()) {
                if (content instanceof McpSchema.TextContent textContent) {
                    System.out.println("  " + textContent.text());
                } else {
                    System.out.println("  Received unexpected result content of type " + content.getClass().getName());
                }
            }

            // Read the results of the get_random_number calls
            System.out.println("\nReading results of get_random_number calls in reverse order...");
            for (int i = callFutures.size() - 1; i >= 0; i--) {
                var numberResult = callFutures.get(i).get();
                System.out.println("Result of get_random_number call " + (i + 1) + ":");
                for (var content : numberResult.content()) {
                    if (content instanceof McpSchema.TextContent textContent) {
                        System.out.println("  " + textContent.text());
                    } else {
                        System.out.println("  Received unexpected result content of type " + content.getClass().getName());
                    }
                }
            }

        } finally {
            // Close the client and transport
            try {
                client.close();
                transport.closeGracefully().block(java.time.Duration.ofSeconds(2));

                // Force shutdown of reactor schedulers to clean up threads
                reactor.core.scheduler.Schedulers.shutdownNow();
            } catch (Exception e) {
                System.err.println("Error closing client: " + e.getMessage());
            }
        }
    }
}
