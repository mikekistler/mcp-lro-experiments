package main

import (
	"context"
	"fmt"
	"log"
	"os"
	"strconv"
	"time"

	"github.com/mark3labs/mcp-go/client"
	"github.com/mark3labs/mcp-go/mcp"
)

func main() {
	if err := run(); err != nil {
		log.Fatalf("Error: %v", err)
	}
}

func run() error {
	// Get delay from environment variable (in minutes) and add 1 minute buffer
	delayMinutes := 1 // default
	if delayEnv := os.Getenv("DELAY"); delayEnv != "" {
		if delay, err := strconv.Atoi(delayEnv); err == nil {
			delayMinutes = delay + 1
		}
	}
	timeout := time.Duration(delayMinutes) * time.Minute

	// Create a context with timeout to handle long-running tool calls
	ctx, cancel := context.WithTimeout(context.Background(), timeout)
	defer cancel()

	// Create stdio client
	mcpClient, err := client.NewStdioMCPClient("dotnet", nil, "run", "--project", "../StdioServer")
	if err != nil {
		return fmt.Errorf("failed to create client: %w", err)
	}
	defer mcpClient.Close()

	// Initialize the client
	initReq := mcp.InitializeRequest{}
	initReq.Params.ProtocolVersion = "2024-11-05"
	initReq.Params.ClientInfo = mcp.Implementation{
		Name:    "GoClient",
		Version: "1.0.0",
	}
	initReq.Params.Capabilities = mcp.ClientCapabilities{}

	_, err = mcpClient.Initialize(ctx, initReq)
	if err != nil {
		return fmt.Errorf("failed to initialize client: %w", err)
	}

	// List available tools
	toolsReq := mcp.ListToolsRequest{}
	toolsResult, err := mcpClient.ListTools(ctx, toolsReq)
	if err != nil {
		return fmt.Errorf("failed to list tools: %w", err)
	}

	fmt.Println("Connected to server with tools:")
	for _, tool := range toolsResult.Tools {
		fmt.Printf("  - %s\n", tool.Name)
	}

	// Call the get_random_number tool and measure duration
	fmt.Println("\nCalling get_random_number")

	startTime := time.Now()
	numberReq := mcp.CallToolRequest{}
	numberReq.Params.Name = "get_random_number"
	numberReq.Params.Arguments = map[string]interface{}{}
	numberResult, err := mcpClient.CallTool(ctx, numberReq)
	if err != nil {
		return fmt.Errorf("failed to call get_random_number: %w", err)
	}
	duration := time.Since(startTime).Seconds()

	fmt.Println("Result of get_random_number call:")
	for _, content := range numberResult.Content {
		if contentMap, ok := content.(map[string]interface{}); ok {
			if text, exists := contentMap["text"]; exists {
				fmt.Printf("  %v\n", text)
			} else {
				fmt.Printf("  Received unexpected result content: %v\n", contentMap)
			}
		} else if textContent, ok := content.(mcp.TextContent); ok {
			fmt.Printf("  %s\n", textContent.Text)
		} else {
			fmt.Printf("  Received unexpected result content of type %T\n", content)
		}
	}

	fmt.Printf("get_random_number call completed in %.1f s\n", duration)

	return nil
}
