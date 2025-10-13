package com.example.javaclient;

import io.modelcontextprotocol.client.McpClient;
import io.modelcontextprotocol.client.transport.ServerParameters;
import io.modelcontextprotocol.client.transport.StdioClientTransport;
import io.modelcontextprotocol.spec.McpSchema;

import java.util.HashMap;
import java.util.List;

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
        // Get delay from environment variable (in minutes) and add 1 minute buffer
        int delayMinutes = 1; // default
        String delayEnv = System.getenv("DELAY");
        if (delayEnv != null && !delayEnv.isEmpty()) {
            try {
                delayMinutes = Integer.parseInt(delayEnv) + 1;
            } catch (NumberFormatException e) {
                // Use default if parsing fails
            }
        }
        java.time.Duration timeout = java.time.Duration.ofMinutes(delayMinutes);

        // Create server parameters for stdio transport
        ServerParameters params = ServerParameters.builder("dotnet")
                .args(List.of("run", "--project", "../StdioServer"))
                .build();

        // Create stdio client transport
        var transport = new StdioClientTransport(params);

        // Create client with timeout configured for long-running tool calls
        var clientSpec = McpClient.sync(transport)
                .clientInfo(new McpSchema.Implementation("JavaClient", "1.0.0"))
                .requestTimeout(timeout);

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

            // Call the get_random_number tool and measure duration
            System.out.println("\nCalling get_random_number");

            long startTime = System.currentTimeMillis();
            var numberRequest = new McpSchema.CallToolRequest("get_random_number", new HashMap<>());
            var numberResult = client.callTool(numberRequest);
            double duration = (System.currentTimeMillis() - startTime) / 1000.0;

            System.out.println("Result of get_random_number call:");
            for (var content : numberResult.content()) {
                if (content instanceof McpSchema.TextContent textContent) {
                    System.out.println("  " + textContent.text());
                } else {
                    System.out.println("  Received unexpected result content of type " + content.getClass().getName());
                }
            }

            System.out.printf("get_random_number call completed in %.1f s%n", duration);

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
