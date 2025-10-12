package main

import (
	"context"
	"fmt"
	"log"
	"sync"

	"github.com/mark3labs/mcp-go/client"
	"github.com/mark3labs/mcp-go/mcp"
)

func main() {
	if err := run(); err != nil {
		log.Fatalf("Error: %v", err)
	}
}

func run() error {
	ctx := context.Background()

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

	// Call the get_random_number tool 5 times without blocking
	fmt.Println("\nCalling get_random_number tool 5 times without blocking...")

	type callResult struct {
		index  int
		result *mcp.CallToolResult
		err    error
	}

	// Create channels and wait group for concurrent calls
	resultChan := make(chan callResult, 5)
	var wg sync.WaitGroup

	// Start 5 concurrent calls to get_random_number
	for i := 0; i < 5; i++ {
		wg.Add(1)
		go func(index int) {
			defer wg.Done()
			req := mcp.CallToolRequest{}
			req.Params.Name = "get_random_number"
			req.Params.Arguments = map[string]interface{}{}
			result, err := mcpClient.CallTool(ctx, req)
			resultChan <- callResult{index: index, result: result, err: err}
		}(i)
	}

	// Call get_random_string once and block until it completes
	fmt.Println("\nCalling get_random_string tool once and blocking until it completes...")
	stringReq := mcp.CallToolRequest{}
	stringReq.Params.Name = "get_random_string"
	stringReq.Params.Arguments = map[string]interface{}{}
	stringResult, err := mcpClient.CallTool(ctx, stringReq)
	if err != nil {
		return fmt.Errorf("failed to call get_random_string: %w", err)
	}

	fmt.Println("Result of get_random_string:")
	for _, content := range stringResult.Content {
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

	// Close the result channel after all goroutines complete
	go func() {
		wg.Wait()
		close(resultChan)
	}()

	// Collect results in order
	results := make([]callResult, 5)
	for result := range resultChan {
		results[result.index] = result
	}

	// Read the results of the get_random_number calls
	fmt.Println("\nReading results of get_random_number calls in reverse order...")
	for i := len(results) - 1; i >= 0; i-- {
		result := results[i]
		if result.err != nil {
			fmt.Printf("Result of get_random_number call %d: Error: %v\n", i+1, result.err)
			continue
		}

		fmt.Printf("Result of get_random_number call %d:\n", i+1)
		for _, content := range result.result.Content {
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
	}

	return nil
}
